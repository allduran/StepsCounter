package crc645308e27e28d38852;


public class PermissionResultCallback
	extends java.lang.Object
	implements
		mono.android.IGCUserPeer,
		androidx.activity.result.ActivityResultCallback
{
/** @hide */
	public static final String __md_methods;
	static {
		__md_methods = 
			"n_onActivityResult:(Ljava/lang/Object;)V:GetOnActivityResult_Ljava_lang_Object_Handler:AndroidX.Activity.Result.IActivityResultCallbackInvoker, Xamarin.AndroidX.Activity\n" +
			"";
		mono.android.Runtime.register ("Plugin.Maui.Health.PermissionResultCallback, Plugin.Maui.Health", PermissionResultCallback.class, __md_methods);
	}

	public PermissionResultCallback ()
	{
		super ();
		if (getClass () == PermissionResultCallback.class) {
			mono.android.TypeManager.Activate ("Plugin.Maui.Health.PermissionResultCallback, Plugin.Maui.Health", "", this, new java.lang.Object[] {  });
		}
	}

	public void onActivityResult (java.lang.Object p0)
	{
		n_onActivityResult (p0);
	}

	private native void n_onActivityResult (java.lang.Object p0);

	private java.util.ArrayList refList;
	public void monodroidAddReference (java.lang.Object obj)
	{
		if (refList == null)
			refList = new java.util.ArrayList ();
		refList.add (obj);
	}

	public void monodroidClearReferences ()
	{
		if (refList != null)
			refList.clear ();
	}
}
