using System;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;
using System.Threading;
using EnvDTE;
using EnvDTE80;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell;
using Task = System.Threading.Tasks.Task;

namespace CopyPathWithLine
{
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [ProvideMenuResource("Menus.ctmenu", 1)]
    [ProvideAutoLoad(VSConstants.UICONTEXT.SolutionExists_string, PackageAutoLoadFlags.BackgroundLoad)]
    [ProvideAutoLoad(VSConstants.UICONTEXT.NoSolution_string, PackageAutoLoadFlags.BackgroundLoad)]
    [Guid(PackageGuidString)]
    public sealed class CopyPathWithLinePackage : AsyncPackage
    {
        public const string PackageGuidString = "7b2e4a1c-3d5f-4e8a-9b1c-2f6d8e0a4c31";
        public static readonly Guid CommandSet = new Guid("c4a9e2d7-1b3f-4c6e-8a5d-9e0f1b2c3d4e");

        public const int CmdLine = 0x0100;
        public const int CmdMethodLine = 0x0101;
        public const int CmdRange = 0x0102;
        public const int CmdMethodRange = 0x0103;

        private DTE2 _dte;

        protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            await JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);

            _dte = await GetServiceAsync(typeof(DTE)) as DTE2;

            if (await GetServiceAsync(typeof(IMenuCommandService)) is OleMenuCommandService mcs)
            {
                Add(mcs, CmdLine, (s, e) => Copy(false, false), null);
                Add(mcs, CmdMethodLine, (s, e) => Copy(true, false), null);
                Add(mcs, CmdRange, (s, e) => Copy(false, true), OnQueryMultiLine);
                Add(mcs, CmdMethodRange, (s, e) => Copy(true, true), OnQueryMultiLine);
            }
        }

        private static void Add(OleMenuCommandService mcs, int id, EventHandler exec, EventHandler query)
        {
            var cmd = new OleMenuCommand(exec, new CommandID(CommandSet, id));
            if (query != null)
                cmd.BeforeQueryStatus += query;
            mcs.AddCommand(cmd);
        }

        private void OnQueryMultiLine(object sender, EventArgs e)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            var cmd = (OleMenuCommand)sender;
            bool multi = TryGetSelection(out _, out int start, out int end) && end > start;
            cmd.Visible = multi;
            cmd.Enabled = multi;
        }

        private bool TryGetSelection(out Document doc, out int start, out int end)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            doc = _dte?.ActiveDocument;
            start = end = 0;

            if (doc == null || !(doc.Selection is TextSelection sel))
                return false;

            if (sel.IsEmpty)
            {
                start = end = sel.ActivePoint.Line;
                return true;
            }

            start = sel.TopPoint.Line;
            end = sel.BottomPoint.Line;

            // Selection ending at column 1 of the next line should not include that line.
            if (end > start && sel.BottomPoint.AtStartOfLine)
                end--;

            return true;
        }

        private void Copy(bool withMethod, bool asRange)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            if (!TryGetSelection(out Document doc, out int start, out int end))
                return;

            var sel = (TextSelection)doc.Selection;
            string text = doc.FullName;

            if (withMethod)
            {
                string method = GetMethodName(doc, sel.IsEmpty ? sel.ActivePoint : sel.TopPoint);
                if (!string.IsNullOrEmpty(method))
                    text += ":" + method;
            }

            text += asRange ? ":" + start + "-" + end : ":" + (sel.IsEmpty ? sel.ActivePoint.Line : start);

            try
            {
                System.Windows.Clipboard.SetText(text);
                _dte.StatusBar.Text = "Copied: " + text;
            }
            catch (COMException)
            {
                _dte.StatusBar.Text = "Clipboard busy, try again.";
            }
        }

        private static string GetMethodName(Document doc, TextPoint point)
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            if (doc.ProjectItem?.FileCodeModel == null)
                return null;

            vsCMElement[] kinds = { vsCMElement.vsCMElementFunction, vsCMElement.vsCMElementProperty };

            foreach (var kind in kinds)
            {
                try
                {
                    CodeElement element = point.CodeElement[kind];
                    if (element != null)
                        return element.Name;
                }
                catch (COMException) { }
                catch (ArgumentException) { }
            }

            return null;
        }
    }
}
