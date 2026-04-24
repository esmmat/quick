using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QzUI
{
    public partial class ProjectSelector : UserControl
    {
        public ProjectSelector()
        {
            InitializeComponent();

            this.ProjectTreeView.SelectedItemChanged += this.OnTreeViewSelectedItemChanged;
            this.ProjectTreeView.PreviewMouseLeftButtonUp += this.OnTreeViewPreviewMouseLeftButtonUp;
            this.ProjectTreeView.MouseDoubleClick += this.OnTreeViewMouseDoubleClick;

            this.ProjectTreeView.AddHandler(TreeViewItem.ExpandedEvent, new RoutedEventHandler(this.OnTreeViewItemExpanded));
            this.ProjectTreeView.AddHandler(TreeViewItem.CollapsedEvent, new RoutedEventHandler(this.OnTreeViewItemCollapsed));
        }

        private void OnTreeViewSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (e.NewValue is ProjectItem projectItem)
            {
                if (this.DataContext is ProjectSelectorViewModel projectSelectorViewModel)
                {
                    projectSelectorViewModel.SelectedProject = projectItem;
                }
            }
        }

        private void OnTreeViewPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (this.DataContext is ProjectSelectorViewModel projectSelectorViewModel &&
                projectSelectorViewModel.SelectedProject != null)
            {
                projectSelectorViewModel.ClickedProject = projectSelectorViewModel.SelectedProject;
            }
        }

        private void OnTreeViewMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (this.DataContext is ProjectSelectorViewModel projectSelectorViewModel &&
                projectSelectorViewModel.SelectedProject != null)
            {
                projectSelectorViewModel.DoubleClickedProject = projectSelectorViewModel.SelectedProject;
                e.Handled = true;
            }
        }

        private void OnTreeViewItemExpanded(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is TreeViewItem treeViewItem &&
                treeViewItem.DataContext is ProjectItem projectItem &&
                this.DataContext is ProjectSelectorViewModel projectSelectorViewModel)
            {
                projectSelectorViewModel.ExpandedProject = projectItem;
            }
        }

        private void OnTreeViewItemCollapsed(object sender, RoutedEventArgs e)
        {
            if (e.OriginalSource is TreeViewItem treeViewItem &&
                treeViewItem.DataContext is ProjectItem projectItem &&
                this.DataContext is ProjectSelectorViewModel projectSelectorViewModel)
            {
                projectSelectorViewModel.CollapsedProject = projectItem;
            }
        }
    }
}
