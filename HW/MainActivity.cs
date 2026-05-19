using Android.App;
using Android.OS;
using Android.Runtime;
using Android.Widget;
using AndroidX.AppCompat.App;

namespace HW
{
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme", MainLauncher = true)]
    public class MainActivity : AppCompatActivity
    {
        
        protected override void OnCreate(Bundle savedInstanceState)
        {
            
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_main);
            
            var btnOk = FindViewById<Button>(Resource.Id.button1);
            btnOk.Click += delegate
            {
                
                Android.App.AlertDialog.Builder alert = new Android.App.AlertDialog.Builder(this);
                alert.SetTitle("Внимание");
                alert.SetMessage("Вы действительно хотите выйти из приложения?");
                alert.SetCancelable(false);
                alert.SetPositiveButton("Да", delegate { Java.Lang.JavaSystem.Exit(0); });
                alert.SetNegativeButton("Нет", delegate { });


                RunOnUiThread(() =>
                {
                    alert.Show();
                });
            };

        }
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }
        
    }
}