using System.Collections;
using System.Text;

namespace ShellReader.Interfaces;

public interface IConsole
{
    #region Properties
    public int BufferWidth { get; }

    public int BufferHeight { get; }

    public object Buffer { get; }

    public ITextCursor Cursor { get; }

    #endregion

    #region Methods
    public ConsoleKeyInfo ReadKey(bool intercept);

    public void Write(object? value = null);

    public void WriteLine(object? value = null);

    #endregion
    
}