using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000181 RID: 385
	[Serializable]
	public class FloatRangeParameter : VolumeParameter<Vector2>
	{
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x0005A6BC File Offset: 0x000588BC
		// (set) Token: 0x06001270 RID: 4720 RVA: 0x0005A718 File Offset: 0x00058918
		public unsafe override Vector2 value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FloatRangeParameter.NativeMethodInfoPtr_get_value_Public_Virtual_get_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FloatRangeParameter.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x0005A778 File Offset: 0x00058978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938911, XrefRangeEnd = 938914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FloatRangeParameter(Vector2 value, float min, float max, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FloatRangeParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FloatRangeParameter.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Single_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x0005A810 File Offset: 0x00058A10
		[CallerCount(0)]
		public unsafe override void Interp(Vector2 from, Vector2 to, float t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref from;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FloatRangeParameter.NativeMethodInfoPtr_Interp_Public_Virtual_Void_Vector2_Vector2_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x0005A898 File Offset: 0x00058A98
		// Note: this type is marked as 'beforefieldinit'.
		static FloatRangeParameter()
		{
			Il2CppClassPointerStore<FloatRangeParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "FloatRangeParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FloatRangeParameter>.NativeClassPtr);
			FloatRangeParameter.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatRangeParameter>.NativeClassPtr, "min");
			FloatRangeParameter.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FloatRangeParameter>.NativeClassPtr, "max");
			FloatRangeParameter.NativeMethodInfoPtr_get_value_Public_Virtual_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatRangeParameter>.NativeClassPtr, 100665294);
			FloatRangeParameter.NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatRangeParameter>.NativeClassPtr, 100665295);
			FloatRangeParameter.NativeMethodInfoPtr__ctor_Public_Void_Vector2_Single_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatRangeParameter>.NativeClassPtr, 100665296);
			FloatRangeParameter.NativeMethodInfoPtr_Interp_Public_Virtual_Void_Vector2_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatRangeParameter>.NativeClassPtr, 100665297);
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x0005A940 File Offset: 0x00058B40
		public FloatRangeParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x0005A94C File Offset: 0x00058B4C
		// (set) Token: 0x06001276 RID: 4726 RVA: 0x0005A974 File Offset: 0x00058B74
		public unsafe float min
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FloatRangeParameter.NativeFieldInfoPtr_min);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FloatRangeParameter.NativeFieldInfoPtr_min)) = value;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x0005A998 File Offset: 0x00058B98
		// (set) Token: 0x06001278 RID: 4728 RVA: 0x0005A9C0 File Offset: 0x00058BC0
		public unsafe float max
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FloatRangeParameter.NativeFieldInfoPtr_max);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FloatRangeParameter.NativeFieldInfoPtr_max)) = value;
			}
		}

		// Token: 0x04000D85 RID: 3461
		private static readonly IntPtr NativeFieldInfoPtr_min;

		// Token: 0x04000D86 RID: 3462
		private static readonly IntPtr NativeFieldInfoPtr_max;

		// Token: 0x04000D87 RID: 3463
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_get_Vector2_0;

		// Token: 0x04000D88 RID: 3464
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_set_Void_Vector2_0;

		// Token: 0x04000D89 RID: 3465
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector2_Single_Single_Boolean_0;

		// Token: 0x04000D8A RID: 3466
		private static readonly IntPtr NativeMethodInfoPtr_Interp_Public_Virtual_Void_Vector2_Vector2_Single_0;
	}
}
