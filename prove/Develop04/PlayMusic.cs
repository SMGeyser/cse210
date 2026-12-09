using NAudio.Wave;
using System.Security.Cryptography;
using System.Threading.Tasks;
public class PlayMusic
{
    private AudioFileReader _filename;
    private WaveOut _output;
    public void StartMusic(string filename)
    {
        _output = new WaveOut();
        _filename = new AudioFileReader(filename);

        _output.Init(_filename);
        _output.Volume = 0.5f;
        _output.Play();
    }
    public void StopMusic()
    {
        _output.Stop();
        _filename.Dispose();
        _output.Dispose();
    }
}