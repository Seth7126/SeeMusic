using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.Serialization;

namespace UnityEngine
{
	// Token: 0x020005A5 RID: 1445
	[Serializable]
	public class MissingReferenceException : Exception
	{
		// Token: 0x06001DE4 RID: 7652 RVA: 0x00060158 File Offset: 0x0005E358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810217, XrefRangeEnd = 810223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MissingReferenceException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MissingReferenceException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MissingReferenceException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x000601A4 File Offset: 0x0005E3A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810223, XrefRangeEnd = 810227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MissingReferenceException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MissingReferenceException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MissingReferenceException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x00060224 File Offset: 0x0005E424
		// Note: this type is marked as 'beforefieldinit'.
		static MissingReferenceException()
		{
			Il2CppClassPointerStore<MissingReferenceException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "MissingReferenceException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MissingReferenceException>.NativeClassPtr);
			MissingReferenceException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MissingReferenceException>.NativeClassPtr, 100665497);
			MissingReferenceException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MissingReferenceException>.NativeClassPtr, 100665498);
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x00054F3F File Offset: 0x0005313F
		public MissingReferenceException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012BB RID: 4795
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040012BC RID: 4796
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
