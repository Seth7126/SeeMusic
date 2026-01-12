using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000034 RID: 52
	public class LocationService
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x000045A4 File Offset: 0x000027A4
		public static bool IsServiceEnabledByUser()
		{
			return LocationService.IsServiceEnabledByUserDelegateField();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004653 File Offset: 0x00002853
		public static LocationServiceStatus GetLocationStatus()
		{
			return LocationService.GetLocationStatusDelegateField();
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00004660 File Offset: 0x00002860
		public static LocationInfo GetLastLocation()
		{
			LocationInfo locationInfo;
			LocationService.GetLastLocation_Injected(out locationInfo);
			return locationInfo;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004675 File Offset: 0x00002875
		public static void SetDesiredAccuracy(float value)
		{
			LocationService.SetDesiredAccuracyDelegateField(value);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00004685 File Offset: 0x00002885
		public static void SetDistanceFilter(float value)
		{
			LocationService.SetDistanceFilterDelegateField(value);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00004695 File Offset: 0x00002895
		public static void StartUpdatingLocation()
		{
			LocationService.StartUpdatingLocationDelegateField();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000046A1 File Offset: 0x000028A1
		public static void StopUpdatingLocation()
		{
			LocationService.StopUpdatingLocationDelegateField();
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000046B0 File Offset: 0x000028B0
		public static LocationService.HeadingInfo GetLastHeading()
		{
			LocationService.HeadingInfo headingInfo;
			LocationService.GetLastHeading_Injected(out headingInfo);
			return headingInfo;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000046C5 File Offset: 0x000028C5
		public static bool IsHeadingUpdatesEnabled()
		{
			return LocationService.IsHeadingUpdatesEnabledDelegateField();
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000046D1 File Offset: 0x000028D1
		public static void SetHeadingUpdatesEnabled(bool value)
		{
			LocationService.SetHeadingUpdatesEnabledDelegateField(value);
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000104 RID: 260 RVA: 0x000046E4 File Offset: 0x000028E4
		public bool isEnabledByUser
		{
			get
			{
				return LocationService.IsServiceEnabledByUser();
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000105 RID: 261 RVA: 0x000046FC File Offset: 0x000028FC
		public LocationServiceStatus status
		{
			get
			{
				return LocationService.GetLocationStatus();
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00004714 File Offset: 0x00002914
		public LocationInfo lastData
		{
			get
			{
				bool flag = this.status != LocationServiceStatus.Running;
				if (flag)
				{
					Debug.Log("Location service updates are not enabled. Check LocationService.status before querying last location.");
				}
				return LocationService.GetLastLocation();
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00004746 File Offset: 0x00002946
		public void Start(float desiredAccuracyInMeters, float updateDistanceInMeters)
		{
			LocationService.SetDesiredAccuracy(desiredAccuracyInMeters);
			LocationService.SetDistanceFilter(updateDistanceInMeters);
			LocationService.StartUpdatingLocation();
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000475D File Offset: 0x0000295D
		public void Start(float desiredAccuracyInMeters)
		{
			this.Start(desiredAccuracyInMeters, 10f);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000476D File Offset: 0x0000296D
		public void Start()
		{
			this.Start(10f, 10f);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00004781 File Offset: 0x00002981
		public void Stop()
		{
			LocationService.StopUpdatingLocation();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000478A File Offset: 0x0000298A
		public static void GetLastLocation_Injected(out LocationInfo ret)
		{
			LocationService.GetLastLocation_InjectedDelegateField(out ret);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000479A File Offset: 0x0000299A
		public static void GetLastHeading_Injected(out LocationService.HeadingInfo ret)
		{
			LocationService.GetLastHeading_InjectedDelegateField(out ret);
		}

		// Token: 0x040000B3 RID: 179
		private static readonly LocationService.IsServiceEnabledByUserDelegate IsServiceEnabledByUserDelegateField = IL2CPP.ResolveICall<LocationService.IsServiceEnabledByUserDelegate>("UnityEngine.LocationService::IsServiceEnabledByUser");

		// Token: 0x040000B4 RID: 180
		private static readonly LocationService.GetLocationStatusDelegate GetLocationStatusDelegateField = IL2CPP.ResolveICall<LocationService.GetLocationStatusDelegate>("UnityEngine.LocationService::GetLocationStatus");

		// Token: 0x040000B5 RID: 181
		private static readonly LocationService.SetDesiredAccuracyDelegate SetDesiredAccuracyDelegateField = IL2CPP.ResolveICall<LocationService.SetDesiredAccuracyDelegate>("UnityEngine.LocationService::SetDesiredAccuracy");

		// Token: 0x040000B6 RID: 182
		private static readonly LocationService.SetDistanceFilterDelegate SetDistanceFilterDelegateField = IL2CPP.ResolveICall<LocationService.SetDistanceFilterDelegate>("UnityEngine.LocationService::SetDistanceFilter");

		// Token: 0x040000B7 RID: 183
		private static readonly LocationService.StartUpdatingLocationDelegate StartUpdatingLocationDelegateField = IL2CPP.ResolveICall<LocationService.StartUpdatingLocationDelegate>("UnityEngine.LocationService::StartUpdatingLocation");

		// Token: 0x040000B8 RID: 184
		private static readonly LocationService.StopUpdatingLocationDelegate StopUpdatingLocationDelegateField = IL2CPP.ResolveICall<LocationService.StopUpdatingLocationDelegate>("UnityEngine.LocationService::StopUpdatingLocation");

		// Token: 0x040000B9 RID: 185
		private static readonly LocationService.IsHeadingUpdatesEnabledDelegate IsHeadingUpdatesEnabledDelegateField = IL2CPP.ResolveICall<LocationService.IsHeadingUpdatesEnabledDelegate>("UnityEngine.LocationService::IsHeadingUpdatesEnabled");

		// Token: 0x040000BA RID: 186
		private static readonly LocationService.SetHeadingUpdatesEnabledDelegate SetHeadingUpdatesEnabledDelegateField = IL2CPP.ResolveICall<LocationService.SetHeadingUpdatesEnabledDelegate>("UnityEngine.LocationService::SetHeadingUpdatesEnabled");

		// Token: 0x040000BB RID: 187
		private static readonly LocationService.GetLastLocation_InjectedDelegate GetLastLocation_InjectedDelegateField = IL2CPP.ResolveICall<LocationService.GetLastLocation_InjectedDelegate>("UnityEngine.LocationService::GetLastLocation_Injected");

		// Token: 0x040000BC RID: 188
		private static readonly LocationService.GetLastHeading_InjectedDelegate GetLastHeading_InjectedDelegateField = IL2CPP.ResolveICall<LocationService.GetLastHeading_InjectedDelegate>("UnityEngine.LocationService::GetLastHeading_Injected");

		// Token: 0x02000035 RID: 53
		public struct HeadingInfo
		{
		}

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x0600010E RID: 270
		private delegate bool IsServiceEnabledByUserDelegate();

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x06000110 RID: 272
		private delegate LocationServiceStatus GetLocationStatusDelegate();

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x06000112 RID: 274
		private delegate void SetDesiredAccuracyDelegate(float value);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x06000114 RID: 276
		private delegate void SetDistanceFilterDelegate(float value);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x06000116 RID: 278
		private delegate void StartUpdatingLocationDelegate();

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x06000118 RID: 280
		private delegate void StopUpdatingLocationDelegate();

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x0600011A RID: 282
		private delegate bool IsHeadingUpdatesEnabledDelegate();

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x0600011C RID: 284
		private delegate void SetHeadingUpdatesEnabledDelegate(bool value);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x0600011E RID: 286
		private delegate void GetLastLocation_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x06000120 RID: 288
		private delegate void GetLastHeading_InjectedDelegate([Out] IntPtr ret);
	}
}
