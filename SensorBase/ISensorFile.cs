/**
 *
 * SensorFile interface definition.
 * 2025-08-09
 * Christian Goertz <chris.goertz@gmx.de>
 */


namespace de.ncdf.SensorBase;

public interface ISensorFile
{
    public void Open(string filePath);
    public int SensorCount();
    public Signal Get(int index);
    public Signal Get(string name);

}

/**
 * 2025-08-09
 * - file created
 * */
