using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.Serialization;

namespace UnityEngine
{
	// Token: 0x020005A4 RID: 1444
	[Serializable]
	public class UnassignedReferenceException : Exception
	{
		// Token: 0x06001DDF RID: 7647 RVA: 0x0005FFBC File Offset: 0x0005E1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810203, XrefRangeEnd = 810209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnassignedReferenceException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnassignedReferenceException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnassignedReferenceException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x00060008 File Offset: 0x0005E208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810209, XrefRangeEnd = 810213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnassignedReferenceException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnassignedReferenceException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnassignedReferenceException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x0006006C File Offset: 0x0005E26C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810213, XrefRangeEnd = 810217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnassignedReferenceException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnassignedReferenceException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnassignedReferenceException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x000600EC File Offset: 0x0005E2EC
		// Note: this type is marked as 'beforefieldinit'.
		static UnassignedReferenceException()
		{
			Il2CppClassPointerStore<UnassignedReferenceException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "UnassignedReferenceException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnassignedReferenceException>.NativeClassPtr);
			UnassignedReferenceException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnassignedReferenceException>.NativeClassPtr, 100665494);
			UnassignedReferenceException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnassignedReferenceException>.NativeClassPtr, 100665495);
			UnassignedReferenceException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnassignedReferenceException>.NativeClassPtr, 100665496);
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x00054F3F File Offset: 0x0005313F
		public UnassignedReferenceException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012B8 RID: 4792
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040012B9 RID: 4793
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040012BA RID: 4794
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
