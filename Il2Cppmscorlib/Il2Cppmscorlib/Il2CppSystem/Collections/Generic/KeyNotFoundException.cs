using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x0200071A RID: 1818
	[Serializable]
	public class KeyNotFoundException : SystemException
	{
		// Token: 0x06005977 RID: 22903 RVA: 0x001E5D7C File Offset: 0x001E3F7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1361330, RefRangeEnd = 1361331, XrefRangeStart = 1361327, XrefRangeEnd = 1361330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyNotFoundException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyNotFoundException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005978 RID: 22904 RVA: 0x001E5DC8 File Offset: 0x001E3FC8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1361332, RefRangeEnd = 1361337, XrefRangeStart = 1361331, XrefRangeEnd = 1361332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyNotFoundException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyNotFoundException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005979 RID: 22905 RVA: 0x001E5E2C File Offset: 0x001E402C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 584217, RefRangeEnd = 584233, XrefRangeStart = 584217, XrefRangeEnd = 584233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyNotFoundException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyNotFoundException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyNotFoundException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600597A RID: 22906 RVA: 0x001E5EAC File Offset: 0x001E40AC
		// Note: this type is marked as 'beforefieldinit'.
		static KeyNotFoundException()
		{
			Il2CppClassPointerStore<KeyNotFoundException>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "KeyNotFoundException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyNotFoundException>.NativeClassPtr);
			KeyNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyNotFoundException>.NativeClassPtr, 100675280);
			KeyNotFoundException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyNotFoundException>.NativeClassPtr, 100675281);
			KeyNotFoundException.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyNotFoundException>.NativeClassPtr, 100675282);
		}

		// Token: 0x0600597B RID: 22907 RVA: 0x0000B268 File Offset: 0x00009468
		public KeyNotFoundException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004B15 RID: 19221
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04004B16 RID: 19222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004B17 RID: 19223
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;
	}
}
