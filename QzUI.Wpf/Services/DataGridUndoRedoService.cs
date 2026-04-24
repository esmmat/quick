using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace QzUI.Services
{
    /// <summary>
    /// Provides undo/redo functionality for DataGrid operations
    /// </summary>
    public class DataGridUndoRedoService
    {
        private readonly Stack<IUndoRedoCommand> _undoStack;
        private readonly Stack<IUndoRedoCommand> _redoStack;
        private const int MaxUndoStackSize = 50;

        public DataGridUndoRedoService()
        {
            _undoStack = new Stack<IUndoRedoCommand>();
            _redoStack = new Stack<IUndoRedoCommand>();
        }

        /// <summary>
        /// Executes a command and adds it to the undo stack
        /// </summary>
        public void ExecuteCommand(IUndoRedoCommand command)
        {
            try
            {
                command.Execute();

                _undoStack.Push(command);

                if (_undoStack.Count > MaxUndoStackSize)
                {
                    var commands = _undoStack.ToArray();
                    _undoStack.Clear();
                    for (int i = commands.Length - MaxUndoStackSize; i < commands.Length; i++)
                    {
                        _undoStack.Push(commands[i]);
                    }
                }

                // Clear redo stack when new command is executed
                _redoStack.Clear();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error executing command: {ex.Message}", "Command Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Undoes the last command
        /// </summary>
        public void Undo()
        {
            if (_undoStack.Count == 0)
            {
                System.Windows.MessageBox.Show("Nothing to undo.", "Undo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var command = _undoStack.Pop();
                command.Undo();
                _redoStack.Push(command);

                System.Windows.MessageBox.Show($"Undone: {command.Description}", "Undo Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error during undo: {ex.Message}", "Undo Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Redoes the last undone command
        /// </summary>
        public void Redo()
        {
            if (_redoStack.Count == 0)
            {
                System.Windows.MessageBox.Show("Nothing to redo.", "Redo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var command = _redoStack.Pop();
                command.Execute();
                _undoStack.Push(command);

                System.Windows.MessageBox.Show($"Redone: {command.Description}", "Redo Successful", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error during redo: {ex.Message}", "Redo Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Clears both undo and redo stacks
        /// </summary>
        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
        }

        /// <summary>
        /// Gets the count of available undo operations
        /// </summary>
        public int UndoCount => _undoStack.Count;

        /// <summary>
        /// Gets the count of available redo operations
        /// </summary>
        public int RedoCount => _redoStack.Count;
    }

    /// <summary>
    /// Interface for undo/redo commands
    /// </summary>
    public interface IUndoRedoCommand
    {
        string Description { get; }
        void Execute();
        void Undo();
    }

    /// <summary>
    /// Command for deleting rows
    /// </summary>
    public class DeleteRowsCommand : IUndoRedoCommand
    {
        private readonly IList _itemsSource;
        private readonly List<object> _deletedItems;
        private readonly List<int> _originalIndices;

        public string Description { get; }

        public DeleteRowsCommand(IList itemsSource, IEnumerable<object> itemsToDelete, string description)
        {
            _itemsSource = itemsSource;
            _deletedItems = itemsToDelete.ToList();
            _originalIndices = new List<int>();
            Description = description;

            // Store original indices
            foreach (var item in _deletedItems)
            {
                _originalIndices.Add(_itemsSource.IndexOf(item));
            }
        }

        public void Execute()
        {
            // Remove items from the collection
            foreach (var item in _deletedItems)
            {
                if (_itemsSource.Contains(item))
                {
                    _itemsSource.Remove(item);
                }
            }
        }

        public void Undo()
        {
            // Restore items to their original positions
            var sortedItems = _deletedItems
                .Select((item, index) => new { Item = item, OriginalIndex = _originalIndices[index] })
                .OrderBy(x => x.OriginalIndex)
                .ToList();

            foreach (var itemInfo in sortedItems)
            {
                var item = itemInfo.Item;
                var originalIndex = itemInfo.OriginalIndex;

                if (originalIndex >= 0 && originalIndex <= _itemsSource.Count)
                {
                    _itemsSource.Insert(originalIndex, item);
                }
                else
                {
                    _itemsSource.Add(item);
                }
            }
        }
    }

    /// <summary>
    /// Command for adding/pasting rows
    /// </summary>
    public class AddRowsCommand : IUndoRedoCommand
    {
        private readonly IList _itemsSource;
        private readonly List<object> _addedItems;

        public string Description { get; }

        public AddRowsCommand(IList itemsSource, IEnumerable<object> itemsToAdd, string description)
        {
            _itemsSource = itemsSource;
            _addedItems = itemsToAdd.ToList();
            Description = description;
        }

        public void Execute()
        {
            foreach (var item in _addedItems)
            {
                _itemsSource.Add(item);
            }
        }

        public void Undo()
        {
            foreach (var item in _addedItems)
            {
                _itemsSource.Remove(item);
            }
        }
    }

    /// <summary>
    /// Command for modifying row data
    /// </summary>
    public class ModifyRowsCommand : IUndoRedoCommand
    {
        private readonly List<object> _items;
        private readonly List<Dictionary<string, object>> _oldValues;
        private readonly List<Dictionary<string, object>> _newValues;

        public string Description { get; }

        public ModifyRowsCommand(IEnumerable<object> items, string description)
        {
            _items = items.ToList();
            _oldValues = new List<Dictionary<string, object>>();
            _newValues = new List<Dictionary<string, object>>();
            Description = description;

            // Store current values as "old values"
            foreach (var item in _items)
            {
                _oldValues.Add(GetObjectProperties(item));
            }
        }

        /// <summary>
        /// Call this after modifying the items to capture the new values
        /// </summary>
        public void CaptureNewValues()
        {
            _newValues.Clear();
            foreach (var item in _items)
            {
                _newValues.Add(GetObjectProperties(item));
            }
        }

        public void Execute()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (i < _newValues.Count)
                {
                    SetObjectProperties(_items[i], _newValues[i]);
                }
            }
        }

        public void Undo()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (i < _oldValues.Count)
                {
                    SetObjectProperties(_items[i], _oldValues[i]);
                }
            }
        }

        private Dictionary<string, object> GetObjectProperties(object obj)
        {
            var properties = new Dictionary<string, object>();
            var type = obj.GetType();

            foreach (var prop in type.GetProperties())
            {
                if (prop.CanRead)
                {
                    try
                    {
                        properties[prop.Name] = prop.GetValue(obj);
                    }
                    catch
                    {
                        // Ignore properties that can't be read
                    }
                }
            }

            return properties;
        }

        private void SetObjectProperties(object obj, Dictionary<string, object> properties)
        {
            var type = obj.GetType();

            foreach (var kvp in properties)
            {
                var prop = type.GetProperty(kvp.Key);
                if (prop != null && prop.CanWrite)
                {
                    try
                    {
                        prop.SetValue(obj, kvp.Value);
                    }
                    catch
                    {
                        // Ignore properties that can't be set
                    }
                }
            }
        }
    }

    /// <summary>
    /// Command specifically for paste operations
    /// </summary>
    public class PasteRowsCommand : IUndoRedoCommand
    {
        private readonly IList _itemsSource;
        private readonly List<object> _pastedItems;

        public string Description { get; }

        public PasteRowsCommand(IList itemsSource, IEnumerable<object> pastedItems, string description)
        {
            _itemsSource = itemsSource;
            _pastedItems = pastedItems.ToList();
            Description = description;
        }

        public void Execute()
        {
            // Add the pasted items to the end of the collection
            foreach (var item in _pastedItems)
            {
                if (!_itemsSource.Contains(item))
                {
                    _itemsSource.Add(item);
                }
            }
        }

        public void Undo()
        {
            foreach (var item in _pastedItems)
            {
                _itemsSource.Remove(item);
            }
        }
    }

    /// <summary>
    /// Wrapper for commands that have already been executed
    /// </summary>
    public class AlreadyExecutedCommand : IUndoRedoCommand
    {
        private readonly IUndoRedoCommand _innerCommand;

        public string Description => _innerCommand.Description;

        public AlreadyExecutedCommand(IUndoRedoCommand innerCommand)
        {
            _innerCommand = innerCommand;
        }

        public void Execute()
        {
            _innerCommand.Execute();
        }

        public void Undo()
        {
            _innerCommand.Undo();
        }
    }
}