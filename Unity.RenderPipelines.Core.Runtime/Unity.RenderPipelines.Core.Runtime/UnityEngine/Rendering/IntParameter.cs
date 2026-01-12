using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000171 RID: 369
	[Serializable]
	public class IntParameter : VolumeParameter<int>
	{
		// Token: 0x06001205 RID: 4613 RVA: 0x0005884C File Offset: 0x00056A4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 938804, XrefRangeEnd = 938807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntParameter(int value, bool overrideState = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntParameter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntParameter.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x000588BC File Offset: 0x00056ABC
		[CallerCount(0)]
		public unsafe override void Interp(int from, int to, float t)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntParameter.NativeMethodInfoPtr_Interp_Public_Virtual_Final_Void_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001207 RID: 4615 RVA: 0x00058938 File Offset: 0x00056B38
		// Note: this type is marked as 'beforefieldinit'.
		static IntParameter()
		{
			Il2CppClassPointerStore<IntParameter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "IntParameter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntParameter>.NativeClassPtr);
			IntParameter.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntParameter>.NativeClassPtr, 100665252);
			IntParameter.NativeMethodInfoPtr_Interp_Public_Virtual_Final_Void_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntParameter>.NativeClassPtr, 100665253);
		}

		// Token: 0x06001208 RID: 4616 RVA: 0x00058990 File Offset: 0x00056B90
		public IntParameter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000D4B RID: 3403
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0;

		// Token: 0x04000D4C RID: 3404
		private static readonly IntPtr NativeMethodInfoPtr_Interp_Public_Virtual_Final_Void_Int32_Int32_Single_0;
	}
}
