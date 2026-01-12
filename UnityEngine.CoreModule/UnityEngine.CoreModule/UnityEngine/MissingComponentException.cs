using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.Serialization;

namespace UnityEngine
{
	// Token: 0x020005A3 RID: 1443
	[Serializable]
	public class MissingComponentException : Exception
	{
		// Token: 0x06001DDA RID: 7642 RVA: 0x0005FE20 File Offset: 0x0005E020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810189, XrefRangeEnd = 810195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MissingComponentException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MissingComponentException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MissingComponentException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DDB RID: 7643 RVA: 0x0005FE6C File Offset: 0x0005E06C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810195, XrefRangeEnd = 810199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MissingComponentException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MissingComponentException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MissingComponentException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x0005FED0 File Offset: 0x0005E0D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 810199, XrefRangeEnd = 810203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MissingComponentException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MissingComponentException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MissingComponentException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x0005FF50 File Offset: 0x0005E150
		// Note: this type is marked as 'beforefieldinit'.
		static MissingComponentException()
		{
			Il2CppClassPointerStore<MissingComponentException>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "MissingComponentException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MissingComponentException>.NativeClassPtr);
			MissingComponentException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MissingComponentException>.NativeClassPtr, 100665491);
			MissingComponentException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MissingComponentException>.NativeClassPtr, 100665492);
			MissingComponentException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MissingComponentException>.NativeClassPtr, 100665493);
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x00054F3F File Offset: 0x0005313F
		public MissingComponentException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040012B5 RID: 4789
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040012B6 RID: 4790
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040012B7 RID: 4791
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
