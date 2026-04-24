using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using QzUI.Services;

namespace QzUI.DataGrid
{
    public class DataGrid : System.Windows.Controls.DataGrid
    {
        private readonly DataGridUndoRedoService _undoRedoService;

        static DataGrid()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DataGrid),
                new FrameworkPropertyMetadata(typeof(DataGrid)));
        }

        public DataGrid()
        {
            SetResourceReference(StyleProperty, "QzUI.DataGridStyle");

            _undoRedoService = new DataGridUndoRedoService();
            this.KeyDown += DataGrid_KeyDown;
            this.PreviewKeyDown += DataGrid_PreviewKeyDown;
            this.PreviewMouseLeftButtonDown += DataGrid_PreviewMouseLeftButtonDown;

            this.BeginningEdit += DataGrid_BeginningEdit;
        }

        /// <summary>
        /// Handles keyboard shortcuts for copy paste operations
        /// </summary>
        private void DataGrid_KeyDown(object sender, KeyEventArgs e)
        {
            // This method is kept as backup - PreviewKeyDown handles the shortcuts
        }

        /// <summary>
        /// Handles keyboard shortcuts with higher priority (PreviewKeyDown)
        /// </summary>
        private void DataGrid_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.C && Keyboard.Modifiers == ModifierKeys.Control)
            {
                CopySelectedRows();
                e.Handled = true;
            }

            else if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control)
            {
                PasteFromClipboard();
                e.Handled = true;
            }

            else if (e.Key == Key.A && Keyboard.Modifiers == ModifierKeys.Control)
            {
                SelectAllRows();
                e.Handled = true;
            }

            else if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control)
            {
                Undo();
                e.Handled = true;
            }

            else if (e.Key == Key.Y && Keyboard.Modifiers == ModifierKeys.Control)
            {
                Redo();
                e.Handled = true;
            }

            else if (e.Key == Key.Delete)
            {
                DeleteSelectedRows();
                e.Handled = true;
            }
        }

        /// <summary>
        /// Enables single click editing 
        /// </summary>
        private void DataGrid_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                var dep = e.OriginalSource as DependencyObject;
                if (dep == null) return;

                if (dep is System.Windows.Controls.Button ||
                    dep is System.Windows.Controls.CheckBox ||
                    dep is System.Windows.Controls.ComboBox ||
                    dep is System.Windows.Controls.Primitives.DatePickerTextBox ||
                    dep is System.Windows.Controls.TextBox)
                {
                    return;
                }

                while (dep != null && !(dep is System.Windows.Controls.DataGridCell))
                {
                    dep = System.Windows.Media.VisualTreeHelper.GetParent(dep);
                }

                var dataGridCell = dep as System.Windows.Controls.DataGridCell;
                if (dataGridCell != null && dataGridCell.Column != null && !dataGridCell.Column.IsReadOnly)
                {
                    DependencyObject row = dataGridCell;
                    while (row != null && !(row is System.Windows.Controls.DataGridRow))
                    {
                        row = System.Windows.Media.VisualTreeHelper.GetParent(row);
                    }

                    var dataGridRow = row as System.Windows.Controls.DataGridRow;
                    if (dataGridRow != null && dataGridRow.Item != null)
                    {
                        SelectedItem = dataGridRow.Item;

                        var isTemplateColumn = dataGridCell.Column is System.Windows.Controls.DataGridTemplateColumn;
                        var hasEditingTemplate = isTemplateColumn &&
                            ((System.Windows.Controls.DataGridTemplateColumn)dataGridCell.Column).CellEditingTemplate != null;

                        if (hasEditingTemplate && !dataGridCell.IsEditing && dataGridCell.IsEnabled)
                        {
                            dataGridCell.Focus();
                            Dispatcher.BeginInvoke(new Action(() =>
                            {
                                if (!dataGridCell.IsEditing)
                                {
                                    BeginEdit();
                                }
                            }), System.Windows.Threading.DispatcherPriority.Background);
                        }
                    }
                }
            }
            catch
            {
                //  ignore any errors to prevent crashes
            }
        }

        /// <summary>
        /// Selects all text when editing begins in a TextBox
        /// </summary>
        private void DataGrid_BeginningEdit(object sender, System.Windows.Controls.DataGridBeginningEditEventArgs e)
        {
            try
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    var cell = GetCell(this, e.Row, e.Column);
                    if (cell != null)
                    {
                        var textBox = FindVisualChild<System.Windows.Controls.TextBox>(cell);
                        if (textBox != null)
                        {
                            textBox.Focus();
                            textBox.SelectAll();
                            textBox.PreviewMouseLeftButtonDown += TextBox_PreviewMouseLeftButtonDown;
                            textBox.LostFocus += TextBox_LostFocus;
                        }
                    }
                }), System.Windows.Threading.DispatcherPriority.Input);
            }
            catch
            {
                //  ignore any errors
            }
        }

        /// <summary>
        /// Prevents mouse click from deselecting text on first click
        /// </summary>
        private void TextBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var textBox = sender as System.Windows.Controls.TextBox;
            if (textBox != null && !textBox.IsKeyboardFocusWithin)
            {
                e.Handled = true;
                textBox.Focus();
                textBox.SelectAll();
            }
        }

        /// <summary>
        /// Clean up event handlers when TextBox loses focus
        /// </summary>
        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            var textBox = sender as System.Windows.Controls.TextBox;
            if (textBox != null)
            {
                textBox.PreviewMouseLeftButtonDown -= TextBox_PreviewMouseLeftButtonDown;
                textBox.LostFocus -= TextBox_LostFocus;
            }
        }

        /// <summary>
        /// Gets a specific cell in the DataGrid
        /// </summary>
        private System.Windows.Controls.DataGridCell GetCell(System.Windows.Controls.DataGrid dataGrid,
            System.Windows.Controls.DataGridRow row, System.Windows.Controls.DataGridColumn column)
        {
            if (row != null && column != null)
            {
                var presenter = FindVisualChild<System.Windows.Controls.Primitives.DataGridCellsPresenter>(row);
                if (presenter != null)
                {
                    var cell = presenter.ItemContainerGenerator.ContainerFromIndex(column.DisplayIndex)
                        as System.Windows.Controls.DataGridCell;
                    if (cell != null)
                        return cell;

                    // If the cell is virtualized, need to bring it into view
                    dataGrid.ScrollIntoView(row, column);
                    cell = presenter.ItemContainerGenerator.ContainerFromIndex(column.DisplayIndex)
                        as System.Windows.Controls.DataGridCell;
                    return cell;
                }
            }
            return null;
        }

        /// <summary>
        /// Finds a visual child of a specific type in the visual tree
        /// </summary>
        private T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            if (obj == null) return null;

            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T)
                {
                    return (T)child;
                }

                var childOfChild = FindVisualChild<T>(child);
                if (childOfChild != null)
                    return childOfChild;
            }
            return null;
        }

        /// <summary>
        /// Copies selected rows to clipboard in CSV format
        /// </summary>
        public void CopySelectedRows()
        {
            DataGridCopyPasteService.CopySelectedRowsToClipboard(this);
        }

        /// <summary>
        /// Pastes data from clipboard into the DataGrid with undo support
        /// </summary>
        public void PasteFromClipboard()
        {
            // Validate ItemsSource is not null
            if (ItemsSource == null)
            {
                System.Windows.MessageBox.Show(Properties.Resources.DataGrid_NoBoundDataSource,
                              Properties.Resources.DataGrid_PasteError, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validate ItemsSource is a list
            if (!(ItemsSource is IList itemsList))
            {
                System.Windows.MessageBox.Show(Properties.Resources.DataGrid_NotIList,
                              Properties.Resources.DataGrid_PasteError, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validate list has items to determine type
            if (itemsList.Count == 0)
            {
                System.Windows.MessageBox.Show(Properties.Resources.DataGrid_PasteError_EmptyDataGrid,
                              Properties.Resources.DataGrid_PasteError, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Type itemType;
            try
            {
                var firstItem = itemsList[0];
                if (firstItem == null)
                {
                    System.Windows.MessageBox.Show(Properties.Resources.DataGrid_DataStructureError,
                                  Properties.Resources.DataGrid_PasteError, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                itemType = firstItem.GetType();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(string.Format(Properties.Resources.DataGrid_ErrorCollectionAccess, ex.Message),
                              Properties.Resources.DataGrid_PasteError, MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {

                var originalCount = itemsList.Count;
                var method = typeof(DataGridCopyPasteService).GetMethod("PasteFromClipboard")
                    ?? throw new InvalidOperationException("PasteFromClipboard method not found");

                var genericMethod = method.MakeGenericMethod(itemType);
                genericMethod.Invoke(null, new object[] { this, ItemsSource });

                if (itemsList.Count > originalCount)
                {
                    var newItems = new List<object>();
                    for (int i = originalCount; i < itemsList.Count; i++)
                    {
                        newItems.Add(itemsList[i]);
                    }

                    // Create a special paste command that tracks the items for undo/redo
                    var command = new PasteRowsCommand(itemsList, newItems, string.Format(Properties.Resources.DataGrid_Command_PasteRows, newItems.Count));
                    _undoRedoService.ExecuteCommand(new AlreadyExecutedCommand(command));
                }
            }
            catch (System.Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                System.Windows.MessageBox.Show(string.Format(Properties.Resources.DataGrid_ErrorPastingData, innerMessage),
                              Properties.Resources.DataGrid_PasteError, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void SelectAllRows()
        {
            if (ItemsSource != null)
            {
                SelectAll();
                System.Windows.MessageBox.Show(string.Format(Properties.Resources.DataGrid_SelectedAllRows, Items.Count),
                    Properties.Resources.DataGrid_SelectAll,
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Deletes selected rows from the DataGrid with undo support
        /// </summary>
        public void DeleteSelectedRows()
        {
            if (SelectedItems == null || SelectedItems.Count == 0)
            {
                System.Windows.MessageBox.Show(Properties.Resources.DataGrid_Delete_NoRowsSelected,
                    Properties.Resources.Common_Delete, MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            var selectedCount = SelectedItems.Count;
            var result = System.Windows.MessageBox.Show(string.Format(Properties.Resources.DataGrid_ConfirmDeleteRows, selectedCount),
                                       Properties.Resources.DataGrid_ConfirmDelete, MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == System.Windows.MessageBoxResult.Yes && ItemsSource is IList itemsList)
            {
                var itemsToRemove = new List<object>();
                foreach (var item in SelectedItems)
                {
                    itemsToRemove.Add(item);
                }

                // Create and execute delete command with undo support
                var deleteCommand = new DeleteRowsCommand(itemsList, itemsToRemove,
                    string.Format(Properties.Resources.DataGrid_Command_DeleteRows, selectedCount));
                _undoRedoService.ExecuteCommand(deleteCommand);

                System.Windows.MessageBox.Show(string.Format(Properties.Resources.DataGrid_ConfirmDeleteRows, selectedCount),
                    Properties.Resources.DataGrid_DeleteSuccesful, MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Undoes the last action
        /// </summary>
        public void Undo()
        {
            _undoRedoService.Undo();
        }

        /// <summary>
        /// Redoes the last undone action
        /// </summary>
        public void Redo()
        {
            _undoRedoService.Redo();
        }

        /// <summary>
        /// Gets the number of available undo operations
        /// </summary>
        public int UndoCount => _undoRedoService.UndoCount;

        /// <summary>
        /// Gets the number of available redo operations
        /// </summary>
        public int RedoCount => _undoRedoService.RedoCount;
    }
}
