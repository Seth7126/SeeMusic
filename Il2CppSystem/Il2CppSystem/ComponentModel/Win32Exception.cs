using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Runtime.InteropServices;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002F8 RID: 760
	[Serializable]
	public class Win32Exception : ExternalException
	{
		// Token: 0x06002C27 RID: 11303 RVA: 0x000DDCD0 File Offset: 0x000DBED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615044, XrefRangeEnd = 615050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Win32Exception()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Exception.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x000DDD1C File Offset: 0x000DBF1C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 615052, RefRangeEnd = 615064, XrefRangeStart = 615050, XrefRangeEnd = 615052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Win32Exception(int error)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Exception.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x000DDD7C File Offset: 0x000DBF7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 615065, RefRangeEnd = 615066, XrefRangeStart = 615064, XrefRangeEnd = 615065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Win32Exception(int error, string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Exception.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x000DDDF4 File Offset: 0x000DBFF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 615070, RefRangeEnd = 615071, XrefRangeStart = 615066, XrefRangeEnd = 615070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Win32Exception(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Exception.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06002C2B RID: 11307 RVA: 0x000DDE74 File Offset: 0x000DC074
		public unsafe int NativeErrorCode
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Exception.NativeMethodInfoPtr_get_NativeErrorCode_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x000DDEC4 File Offset: 0x000DC0C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 615071, XrefRangeEnd = 615075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Win32Exception.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x000DDF48 File Offset: 0x000DC148
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 615158, RefRangeEnd = 615160, XrefRangeStart = 615075, XrefRangeEnd = 615158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetErrorMessage(int error)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Exception.NativeMethodInfoPtr_GetErrorMessage_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x000DDF98 File Offset: 0x000DC198
		// Note: this type is marked as 'beforefieldinit'.
		static Win32Exception()
		{
			Il2CppClassPointerStore<Win32Exception>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "Win32Exception");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr);
			Win32Exception.NativeFieldInfoPtr_nativeErrorCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr, "nativeErrorCode");
			Win32Exception.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr, 100668612);
			Win32Exception.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr, 100668613);
			Win32Exception.NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr, 100668614);
			Win32Exception.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr, 100668615);
			Win32Exception.NativeMethodInfoPtr_get_NativeErrorCode_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr, 100668616);
			Win32Exception.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr, 100668617);
			Win32Exception.NativeMethodInfoPtr_GetErrorMessage_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Exception>.NativeClassPtr, 100668618);
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x000DE068 File Offset: 0x000DC268
		public Win32Exception(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06002C30 RID: 11312 RVA: 0x000DE074 File Offset: 0x000DC274
		// (set) Token: 0x06002C31 RID: 11313 RVA: 0x000DE09C File Offset: 0x000DC29C
		public unsafe int nativeErrorCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32Exception.NativeFieldInfoPtr_nativeErrorCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Win32Exception.NativeFieldInfoPtr_nativeErrorCode)) = value;
			}
		}

		// Token: 0x04002288 RID: 8840
		private static readonly IntPtr NativeFieldInfoPtr_nativeErrorCode;

		// Token: 0x04002289 RID: 8841
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400228A RID: 8842
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400228B RID: 8843
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_String_0;

		// Token: 0x0400228C RID: 8844
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400228D RID: 8845
		private static readonly IntPtr NativeMethodInfoPtr_get_NativeErrorCode_Public_get_Int32_0;

		// Token: 0x0400228E RID: 8846
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400228F RID: 8847
		private static readonly IntPtr NativeMethodInfoPtr_GetErrorMessage_Internal_Static_String_Int32_0;
	}
}
