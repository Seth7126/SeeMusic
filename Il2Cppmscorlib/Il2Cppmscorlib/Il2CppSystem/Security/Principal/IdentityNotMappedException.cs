using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Security.Principal
{
	// Token: 0x020003E8 RID: 1000
	[Serializable]
	public sealed class IdentityNotMappedException : SystemException
	{
		// Token: 0x060030D0 RID: 12496 RVA: 0x001129A8 File Offset: 0x00110BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1316155, XrefRangeEnd = 1316159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentityNotMappedException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentityNotMappedException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentityNotMappedException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030D1 RID: 12497 RVA: 0x001129F4 File Offset: 0x00110BF4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 584208, RefRangeEnd = 584214, XrefRangeStart = 584208, XrefRangeEnd = 584214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentityNotMappedException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentityNotMappedException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentityNotMappedException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x00112A58 File Offset: 0x00110C58
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializationInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(streamingContext));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentityNotMappedException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x00112AD0 File Offset: 0x00110CD0
		// Note: this type is marked as 'beforefieldinit'.
		static IdentityNotMappedException()
		{
			Il2CppClassPointerStore<IdentityNotMappedException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Principal", "IdentityNotMappedException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentityNotMappedException>.NativeClassPtr);
			IdentityNotMappedException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityNotMappedException>.NativeClassPtr, 100670178);
			IdentityNotMappedException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityNotMappedException>.NativeClassPtr, 100670179);
			IdentityNotMappedException.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentityNotMappedException>.NativeClassPtr, 100670180);
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x0000B268 File Offset: 0x00009468
		public IdentityNotMappedException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002A7F RID: 10879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002A80 RID: 10880
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04002A81 RID: 10881
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;
	}
}
