using NAudio.Wave;

namespace MicroWAV;

/// <summary>
/// Sample provider that allows changing playback speed dynamically
/// </summary>
public class VariSpeedSampleProvider : ISampleProvider
{
    private readonly ISampleProvider sourceProvider;
    private float playbackRate = 1.0f;
    private float[] sourceBuffer;
    private int sourceBufferPosition;
    private int sourceBufferLength;
    private float position;

    public VariSpeedSampleProvider(ISampleProvider sourceProvider)
    {
        this.sourceProvider = sourceProvider;
        this.sourceBuffer = new float[sourceProvider.WaveFormat.SampleRate * sourceProvider.WaveFormat.Channels];
    }

    public float PlaybackRate
    {
        get => playbackRate;
        set => playbackRate = value > 0 ? value : 1.0f;
    }

    public WaveFormat WaveFormat => sourceProvider.WaveFormat;

    public int Read(float[] buffer, int offset, int count)
    {
        int samplesRead = 0;

        while (samplesRead < count)
        {
            // Fill source buffer if needed
            if (sourceBufferPosition >= sourceBufferLength)
            {
                sourceBufferLength = sourceProvider.Read(sourceBuffer, 0, sourceBuffer.Length);
                sourceBufferPosition = 0;
                position = 0;

                if (sourceBufferLength == 0)
                {
                    // No more data
                    break;
                }
            }

            // Calculate source position based on playback rate
            int sourceIndex = sourceBufferPosition + (int)position;

            if (sourceIndex >= sourceBufferLength)
            {
                sourceBufferPosition = sourceBufferLength;
                continue;
            }

            // Simple nearest-neighbor resampling
            buffer[offset + samplesRead] = sourceBuffer[sourceIndex];
            samplesRead++;

            // Advance position by playback rate
            position += playbackRate;

            // Move to next sample if needed
            while (position >= 1.0f)
            {
                position -= 1.0f;
                sourceBufferPosition++;

                if (sourceBufferPosition >= sourceBufferLength)
                {
                    break;
                }
            }
        }

        return samplesRead;
    }
}
