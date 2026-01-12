using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000028 RID: 40
	public class Gyroscope
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x0000435C File Offset: 0x0000255C
		public static Vector3 rotationRate_Internal(int idx)
		{
			Vector3 vector;
			Gyroscope.rotationRate_Internal_Injected(idx, out vector);
			return vector;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004374 File Offset: 0x00002574
		public static Vector3 rotationRateUnbiased_Internal(int idx)
		{
			Vector3 vector;
			Gyroscope.rotationRateUnbiased_Internal_Injected(idx, out vector);
			return vector;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000438C File Offset: 0x0000258C
		public static Vector3 gravity_Internal(int idx)
		{
			Vector3 vector;
			Gyroscope.gravity_Internal_Injected(idx, out vector);
			return vector;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000043A4 File Offset: 0x000025A4
		public static Vector3 userAcceleration_Internal(int idx)
		{
			Vector3 vector;
			Gyroscope.userAcceleration_Internal_Injected(idx, out vector);
			return vector;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000043BC File Offset: 0x000025BC
		public static Quaternion attitude_Internal(int idx)
		{
			Quaternion quaternion;
			Gyroscope.attitude_Internal_Injected(idx, out quaternion);
			return quaternion;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x000043D2 File Offset: 0x000025D2
		public static bool getEnabled_Internal(int idx)
		{
			return Gyroscope.getEnabled_InternalDelegateField(idx);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004478 File Offset: 0x00002678
		public static void setEnabled_Internal(int idx, bool enabled)
		{
			Gyroscope.setEnabled_InternalDelegateField(idx, enabled);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000448C File Offset: 0x0000268C
		public static float getUpdateInterval_Internal(int idx)
		{
			return Gyroscope.getUpdateInterval_InternalDelegateField(idx);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000449C File Offset: 0x0000269C
		public static void setUpdateInterval_Internal(int idx, float interval)
		{
			Gyroscope.setUpdateInterval_InternalDelegateField(idx, interval);
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00003B9D File Offset: 0x00001D9D
		public Vector3 rotationRate
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00003B9D File Offset: 0x00001D9D
		public Vector3 rotationRateUnbiased
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00003B9D File Offset: 0x00001D9D
		public Vector3 gravity
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00003B9D File Offset: 0x00001D9D
		public Vector3 userAcceleration
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00003B9D File Offset: 0x00001D9D
		public Quaternion attitude
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00003B9D File Offset: 0x00001D9D
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00003B9D File Offset: 0x00001D9D
		public bool enabled
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00003B9D File Offset: 0x00001D9D
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00003B9D File Offset: 0x00001D9D
		public float updateInterval
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000044B0 File Offset: 0x000026B0
		public static void rotationRate_Internal_Injected(int idx, out Vector3 ret)
		{
			Gyroscope.rotationRate_Internal_InjectedDelegateField(idx, out ret);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000044C4 File Offset: 0x000026C4
		public static void rotationRateUnbiased_Internal_Injected(int idx, out Vector3 ret)
		{
			Gyroscope.rotationRateUnbiased_Internal_InjectedDelegateField(idx, out ret);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000044D8 File Offset: 0x000026D8
		public static void gravity_Internal_Injected(int idx, out Vector3 ret)
		{
			Gyroscope.gravity_Internal_InjectedDelegateField(idx, out ret);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000044EC File Offset: 0x000026EC
		public static void userAcceleration_Internal_Injected(int idx, out Vector3 ret)
		{
			Gyroscope.userAcceleration_Internal_InjectedDelegateField(idx, out ret);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004500 File Offset: 0x00002700
		public static void attitude_Internal_Injected(int idx, out Quaternion ret)
		{
			Gyroscope.attitude_Internal_InjectedDelegateField(idx, out ret);
		}

		// Token: 0x0400009F RID: 159
		private static readonly Gyroscope.getEnabled_InternalDelegate getEnabled_InternalDelegateField = IL2CPP.ResolveICall<Gyroscope.getEnabled_InternalDelegate>("UnityEngine.Gyroscope::getEnabled_Internal");

		// Token: 0x040000A0 RID: 160
		private static readonly Gyroscope.setEnabled_InternalDelegate setEnabled_InternalDelegateField = IL2CPP.ResolveICall<Gyroscope.setEnabled_InternalDelegate>("UnityEngine.Gyroscope::setEnabled_Internal");

		// Token: 0x040000A1 RID: 161
		private static readonly Gyroscope.getUpdateInterval_InternalDelegate getUpdateInterval_InternalDelegateField = IL2CPP.ResolveICall<Gyroscope.getUpdateInterval_InternalDelegate>("UnityEngine.Gyroscope::getUpdateInterval_Internal");

		// Token: 0x040000A2 RID: 162
		private static readonly Gyroscope.setUpdateInterval_InternalDelegate setUpdateInterval_InternalDelegateField = IL2CPP.ResolveICall<Gyroscope.setUpdateInterval_InternalDelegate>("UnityEngine.Gyroscope::setUpdateInterval_Internal");

		// Token: 0x040000A3 RID: 163
		private static readonly Gyroscope.rotationRate_Internal_InjectedDelegate rotationRate_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Gyroscope.rotationRate_Internal_InjectedDelegate>("UnityEngine.Gyroscope::rotationRate_Internal_Injected");

		// Token: 0x040000A4 RID: 164
		private static readonly Gyroscope.rotationRateUnbiased_Internal_InjectedDelegate rotationRateUnbiased_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Gyroscope.rotationRateUnbiased_Internal_InjectedDelegate>("UnityEngine.Gyroscope::rotationRateUnbiased_Internal_Injected");

		// Token: 0x040000A5 RID: 165
		private static readonly Gyroscope.gravity_Internal_InjectedDelegate gravity_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Gyroscope.gravity_Internal_InjectedDelegate>("UnityEngine.Gyroscope::gravity_Internal_Injected");

		// Token: 0x040000A6 RID: 166
		private static readonly Gyroscope.userAcceleration_Internal_InjectedDelegate userAcceleration_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Gyroscope.userAcceleration_Internal_InjectedDelegate>("UnityEngine.Gyroscope::userAcceleration_Internal_Injected");

		// Token: 0x040000A7 RID: 167
		private static readonly Gyroscope.attitude_Internal_InjectedDelegate attitude_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Gyroscope.attitude_Internal_InjectedDelegate>("UnityEngine.Gyroscope::attitude_Internal_Injected");

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000E2 RID: 226
		private delegate bool getEnabled_InternalDelegate(int idx);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060000E4 RID: 228
		private delegate void setEnabled_InternalDelegate(int idx, bool enabled);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x060000E6 RID: 230
		private delegate float getUpdateInterval_InternalDelegate(int idx);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060000E8 RID: 232
		private delegate void setUpdateInterval_InternalDelegate(int idx, float interval);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060000EA RID: 234
		private delegate void rotationRate_Internal_InjectedDelegate(int idx, [Out] IntPtr ret);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060000EC RID: 236
		private delegate void rotationRateUnbiased_Internal_InjectedDelegate(int idx, [Out] IntPtr ret);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x060000EE RID: 238
		private delegate void gravity_Internal_InjectedDelegate(int idx, [Out] IntPtr ret);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x060000F0 RID: 240
		private delegate void userAcceleration_Internal_InjectedDelegate(int idx, [Out] IntPtr ret);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060000F2 RID: 242
		private delegate void attitude_Internal_InjectedDelegate(int idx, [Out] IntPtr ret);
	}
}
