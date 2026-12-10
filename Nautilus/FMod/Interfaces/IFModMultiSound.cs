using FMOD;

namespace Nautilus.FMod.Interfaces;

/// <summary>
/// An interface for Fmod 
/// </summary>
public interface IFModMultiSound : IFModSound
{
    /// <summary>
    /// Retrieves all the sound clips the multi sound could play
    /// </summary>
    /// <returns>All the sound clips the multi sound could play</returns>
    public Sound[] GetSoundClips();
}