using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000179 RID: 377
	[Serializable]
	public class FloatParameter : VolumeParameter<float>
	{
		// Token: 0x0600123A RID: 4666 RVA: 0x00059784 File Offset: 0x00057984
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 938830, RefRangeEnd = 938831, XrefRangeStart = 938827, XrefRangeEnd = 938830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FloatParameter(float value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FloatParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FloatParameter.NativeMethodInfoPtr__ctor_Public_Void_Single_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x000597F4 File Offset: 0x000579F4
		[CallerCount(0)]
		public unsafe override void Interp(float from, float to, float t)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FloatParameter.NativeMethodInfoPtr_Interp_Public_Virtual_Final_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x00059870 File Offset: 0x00057A70
		// Note: this type is marked as 'beforefieldinit'.
		static FloatParameter()
		{
			Il2CppClassPointerStore<FloatParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "FloatParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FloatParameter>.NativeClassPtr);
			FloatParameter.NativeMethodInfoPtr__ctor_Public_Void_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatParameter>.NativeClassPtr, 100665273);
			FloatParameter.NativeMethodInfoPtr_Interp_Public_Virtual_Final_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FloatParameter>.NativeClassPtr, 100665274);
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x000598C8 File Offset: 0x00057AC8
		public FloatParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D68 RID: 3432
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Boolean_0;

		// Token: 0x04000D69 RID: 3433
		private static readonly IntPtr NativeMethodInfoPtr_Interp_Public_Virtual_Final_Void_Single_Single_Single_0;
	}
}
