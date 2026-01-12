using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000E3 RID: 227
	public class Motion : Object
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x000085B0 File Offset: 0x000067B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1166890, XrefRangeEnd = 1166894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Motion()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Motion>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Motion.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000085FC File Offset: 0x000067FC
		public unsafe bool isLooping
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1166896, RefRangeEnd = 1166897, XrefRangeStart = 1166894, XrefRangeEnd = 1166896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Motion.NativeMethodInfoPtr_get_isLooping_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000864C File Offset: 0x0000684C
		// Note: this type is marked as 'beforefieldinit'.
		static Motion()
		{
			Il2CppClassPointerStore<Motion>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine", "Motion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Motion>.NativeClassPtr);
			Motion.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Motion>.NativeClassPtr, "<isAnimatorMotion>k__BackingField");
			Motion.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Motion>.NativeClassPtr, 100663354);
			Motion.NativeMethodInfoPtr_get_isLooping_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Motion>.NativeClassPtr, 100663355);
			Motion.get_averageDurationDelegateField = IL2CPP.ResolveICall<Motion.get_averageDurationDelegate>("UnityEngine.Motion::get_averageDuration");
			Motion.get_averageAngularSpeedDelegateField = IL2CPP.ResolveICall<Motion.get_averageAngularSpeedDelegate>("UnityEngine.Motion::get_averageAngularSpeed");
			Motion.get_apparentSpeedDelegateField = IL2CPP.ResolveICall<Motion.get_apparentSpeedDelegate>("UnityEngine.Motion::get_apparentSpeed");
			Motion.get_legacyDelegateField = IL2CPP.ResolveICall<Motion.get_legacyDelegate>("UnityEngine.Motion::get_legacy");
			Motion.get_isHumanMotionDelegateField = IL2CPP.ResolveICall<Motion.get_isHumanMotionDelegate>("UnityEngine.Motion::get_isHumanMotion");
			Motion.get_averageSpeed_InjectedDelegateField = IL2CPP.ResolveICall<Motion.get_averageSpeed_InjectedDelegate>("UnityEngine.Motion::get_averageSpeed_Injected");
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x000072CE File Offset: 0x000054CE
		public Motion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00008714 File Offset: 0x00006914
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0000873C File Offset: 0x0000693C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Motion.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Motion.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000875D File Offset: 0x0000695D
		public float averageDuration
		{
			get
			{
				return Motion.get_averageDurationDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0000876F File Offset: 0x0000696F
		public float averageAngularSpeed
		{
			get
			{
				return Motion.get_averageAngularSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x00008784 File Offset: 0x00006984
		public Vector3 averageSpeed
		{
			get
			{
				Vector3 vector;
				this.get_averageSpeed_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x0000879A File Offset: 0x0000699A
		public float apparentSpeed
		{
			get
			{
				return Motion.get_apparentSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x000087AC File Offset: 0x000069AC
		public bool legacy
		{
			get
			{
				return Motion.get_legacyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x000087BE File Offset: 0x000069BE
		public bool isHumanMotion
		{
			get
			{
				return Motion.get_isHumanMotionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000087D0 File Offset: 0x000069D0
		public bool ValidateIfRetargetable(bool val)
		{
			return false;
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x00005CD9 File Offset: 0x00003ED9
		public bool isAnimatorMotion
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x000087E3 File Offset: 0x000069E3
		public void get_averageSpeed_Injected(out Vector3 ret)
		{
			Motion.get_averageSpeed_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_get_isLooping_Public_get_Boolean_0;

		// Token: 0x04000174 RID: 372
		private static readonly Motion.get_averageDurationDelegate get_averageDurationDelegateField;

		// Token: 0x04000175 RID: 373
		private static readonly Motion.get_averageAngularSpeedDelegate get_averageAngularSpeedDelegateField;

		// Token: 0x04000176 RID: 374
		private static readonly Motion.get_apparentSpeedDelegate get_apparentSpeedDelegateField;

		// Token: 0x04000177 RID: 375
		private static readonly Motion.get_legacyDelegate get_legacyDelegateField;

		// Token: 0x04000178 RID: 376
		private static readonly Motion.get_isHumanMotionDelegate get_isHumanMotionDelegateField;

		// Token: 0x04000179 RID: 377
		private static readonly Motion.get_averageSpeed_InjectedDelegate get_averageSpeed_InjectedDelegateField;

		// Token: 0x020000E4 RID: 228
		// (Invoke) Token: 0x06000405 RID: 1029
		private delegate float get_averageDurationDelegate(IntPtr @this);

		// Token: 0x020000E5 RID: 229
		// (Invoke) Token: 0x06000407 RID: 1031
		private delegate float get_averageAngularSpeedDelegate(IntPtr @this);

		// Token: 0x020000E6 RID: 230
		// (Invoke) Token: 0x06000409 RID: 1033
		private delegate float get_apparentSpeedDelegate(IntPtr @this);

		// Token: 0x020000E7 RID: 231
		// (Invoke) Token: 0x0600040B RID: 1035
		private delegate bool get_legacyDelegate(IntPtr @this);

		// Token: 0x020000E8 RID: 232
		// (Invoke) Token: 0x0600040D RID: 1037
		private delegate bool get_isHumanMotionDelegate(IntPtr @this);

		// Token: 0x020000E9 RID: 233
		// (Invoke) Token: 0x0600040F RID: 1039
		private delegate void get_averageSpeed_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);
	}
}
