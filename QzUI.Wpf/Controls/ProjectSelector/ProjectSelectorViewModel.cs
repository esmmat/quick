using QzUI.Common;
using System;
using System.Collections.ObjectModel;

namespace QzUI
{
    public class DesignTime_ProjectSelectorViewModel : ProjectSelectorViewModel
    {
        public DesignTime_ProjectSelectorViewModel()
        {
            ProjectItem projectItemRoot = new ProjectItem
            {
                DisplayName = "Global Root",
                IconGlyph = FluentIcons.Glyph_Globe,
                IsProjectGroup = true,
                IsExpanded = true,
                RefreshCommand = new RelayCommand(() => { /* Do nothing for design time */ })
            };

            ProjectItem porojectItemGroup1 = new ProjectItem
            {
                DisplayName = "Lab Projects",
                IconGlyph = FluentIcons.Glyph_FolderOpen,
                IsProjectGroup = true,
                IsExpanded = true
            };

            porojectItemGroup1.Subprojects.Add(new ProjectItem
            {
                DisplayName = "Analysis Project A",
                IconGlyph = FluentIcons.Glyph_Library,
                IsProjectGroup = false
            });

            porojectItemGroup1.Subprojects.Add(new ProjectItem
            {
                DisplayName = "Analysis Project B",
                IconGlyph = FluentIcons.Glyph_Library,
                IsProjectGroup = false
            });

            porojectItemGroup1.Subprojects.Add(new ProjectItem
            {
                DisplayName = "Quality Control",
                IconGlyph = FluentIcons.Glyph_Library,
                IsProjectGroup = false
            });

            ProjectItem projectItemGroup2 = new ProjectItem
            {
                DisplayName = "Research Projects",
                IconGlyph = FluentIcons.Glyph_FolderOpen,
                IsProjectGroup = true,
                IsExpanded = false
            };

            projectItemGroup2.Subprojects.Add(new ProjectItem
            {
                DisplayName = "Method Development",
                IconGlyph = FluentIcons.Glyph_Library,
                IsProjectGroup = false
            });

            projectItemGroup2.Subprojects.Add(new ProjectItem
            {
                DisplayName = "Validation Studies",
                IconGlyph = FluentIcons.Glyph_Library,
                IsProjectGroup = false
            });

            projectItemRoot.Subprojects.Add(porojectItemGroup1);
            projectItemRoot.Subprojects.Add(projectItemGroup2);

            projectItemRoot.Subprojects.Add(new ProjectItem
            {
                DisplayName = "Archive",
                IconGlyph = FluentIcons.Glyph_Library,
                IsProjectGroup = false
            });

            this.Projects.Add(projectItemRoot);
            this.UpdateTreeLevels();

            this.SelectedProject = projectItemRoot;
        }
    }

    public class ProjectSelectorViewModel : ViewModelBase
    {
        public event EventHandler<ProjectItem> SelectionChanged;
        public event EventHandler<ProjectItem> ItemClicked;
        public event EventHandler<ProjectItem> ItemDoubleClicked;
        public event EventHandler<ProjectItem> ItemExpanded;
        public event EventHandler<ProjectItem> ItemCollapsed;

        private ObservableCollection<ProjectItem> _projects = new ObservableCollection<ProjectItem>();
        public ObservableCollection<ProjectItem> Projects
        {
            get { return _projects; }
            set
            {
                this.SetProperty(ref _projects, value);
                this.UpdateTreeLevels();
            }
        }

        private ProjectItem _selectedProject;
        public ProjectItem SelectedProject
        {
            get { return _selectedProject; }
            set
            {
                this.SetProperty(ref _selectedProject, value);
                if (value != null)
                {
                    this.SelectionChanged?.Invoke(this, value);
                }
            }
        }

        private ProjectItem _clickedProject;
        public ProjectItem ClickedProject
        {
            get { return _clickedProject; }
            set
            {
                this.SetProperty(ref _clickedProject, value);
                if (value != null)
                {
                    this.ItemClicked?.Invoke(this, value);
                }
            }
        }

        private ProjectItem _doubleClickedProject;
        public ProjectItem DoubleClickedProject
        {
            get { return _doubleClickedProject; }
            set
            {
                this.SetProperty(ref _doubleClickedProject, value);
                if (value != null)
                {
                    this.ItemDoubleClicked?.Invoke(this, value);
                }
            }
        }

        private ProjectItem _expandedProject;
        public ProjectItem ExpandedProject
        {
            get { return _expandedProject; }
            set
            {
                this.SetProperty(ref _expandedProject, value);
                if (value != null)
                {
                    this.ItemExpanded?.Invoke(this, value);
                }
            }
        }

        private ProjectItem _collapsedProject;
        public ProjectItem CollapsedProject
        {
            get { return _collapsedProject; }
            set
            {
                this.SetProperty(ref _collapsedProject, value);
                if (value != null)
                {
                    this.ItemCollapsed?.Invoke(this, value);
                }
            }
        }

        public void UpdateTreeLevels()
        {
            if (this._projects == null) return;

            foreach (ProjectItem project in this._projects)
            {
                project.SetTreeLevel(0);
            }
        }
    }
}
