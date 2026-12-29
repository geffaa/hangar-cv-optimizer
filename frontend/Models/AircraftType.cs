namespace HangarDashboard.Models;

public enum Silhouette { Jet, TwinProp, SingleProp }

/// <summary>Published wingspan and length of common business and light aircraft, in metres.</summary>
public record AircraftType(string Name, double WingspanM, double LengthM, Silhouette Shape)
{
    public static readonly IReadOnlyList<AircraftType> All =
    [
        new("Gulfstream G650", 30.36, 30.41, Silhouette.Jet),
        new("Challenger 350", 21.0, 20.9, Silhouette.Jet),
        new("Citation CJ3+", 16.26, 15.59, Silhouette.Jet),
        new("Phenom 300E", 15.91, 15.64, Silhouette.Jet),
        new("King Air 350", 17.65, 14.22, Silhouette.TwinProp),
        new("Pilatus PC-12", 16.28, 14.40, Silhouette.SingleProp),
        new("Cessna 172", 11.0, 8.28, Silhouette.SingleProp),
    ];

    /// <summary>
    /// Top-down outline in a unit box, nose toward +x. Scaled by length and
    /// wingspan it fills exactly the rectangle the solver works with.
    /// </summary>
    public static string Outline(Silhouette shape) => shape switch
    {
        Silhouette.Jet =>
            "M.5 0C.48 .025 .43 .042 .36 .045L.12 .047L-.13 .5L-.2 .5L-.1 .047L-.19 .046L-.2 .06L-.155 .062C-.143 .07 -.143 .088 -.155 .096L-.27 .093L-.3 .078L-.27 .062L-.25 .059L-.26 .042L-.36 .035L-.45 .19L-.5 .19L-.46 0"
            + "L-.5 -.19L-.45 -.19L-.36 -.035L-.26 -.042L-.25 -.059L-.27 -.062L-.3 -.078L-.27 -.093L-.155 -.096C-.143 -.088 -.143 -.07 -.155 -.062L-.2 -.06L-.19 -.046L-.1 -.047L-.2 -.5L-.13 -.5L.12 -.047L.36 -.045C.43 -.042 .48 -.025 .5 0Z",
        Silhouette.TwinProp =>
            "M.5 0C.48 .025 .42 .042 .34 .045L.14 .048L.13 .13L.3 .135L.3 .19L.12 .195L.07 .5L-.03 .5L-.07 .048L-.35 .025L-.4 .17L-.49 .17L-.5 0"
            + "L-.49 -.17L-.4 -.17L-.35 -.025L-.07 -.048L-.03 -.5L.07 -.5L.12 -.195L.3 -.19L.3 -.135L.13 -.13L.14 -.048L.34 -.045C.42 -.042 .48 -.025 .5 0Z",
        _ =>
            "M.5 0L.46 .035L.36 .045L.14 .05L.1 .5L-.02 .5L-.07 .048L-.36 .022L-.4 .16L-.49 .16L-.5 0"
            + "L-.49 -.16L-.4 -.16L-.36 -.022L-.07 -.048L-.02 -.5L.1 -.5L.14 -.05L.36 -.045L.46 -.035Z",
    };
}
