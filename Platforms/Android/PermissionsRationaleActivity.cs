using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Widget;

namespace StepsCounter.Platforms.Android;

// Pantalla que Android puede abrir para explicar por qué se solicita acceso a datos de salud.
[Activity(Name = "com.alduran.stepscounter.PermissionsRationaleActivity", Exported = true)]
[IntentFilter(new[] { "androidx.health.ACTION_SHOW_PERMISSIONS_RATIONALE" })]
public class PermissionsRationaleActivity : global::Android.App.Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        // Se usa una vista nativa sencilla porque esta actividad no forma parte de la navegación MAUI.
        var text = new TextView(this)
        {
            Text = "StepsCounter lee tus pasos para calcular la distancia recorrida."
        };
        text.SetPadding(48, 48, 48, 48);
        SetContentView(text);
    }
}
