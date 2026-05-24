using Microsoft.Win32;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace _3dviewer
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _fileContent;

        public string FileContent
        {
            get
            {
                return _fileContent;
            }

            set
            {
                _fileContent = value;
                OnPropertyChanged();
            }
        }

        public ICommand OpenFileCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            OpenFileCommand = new RelayCommand(OpenFile);
        }

        private void OpenFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            openFileDialog.Filter = "Text File *.txt | *.txt";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    FileContent = File.ReadAllText(openFileDialog.FileName);
                }
                catch (IOException ex)
                {
                    Trace.TraceError($"Error occurred when reading the file content: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Trace.TraceError($"Error occurred: {ex.Message}");
                }
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

    }
}
