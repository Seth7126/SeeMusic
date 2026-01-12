using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x0200001E RID: 30
	[Serializable]
	public class JsonException : Exception
	{
		// Token: 0x0600009B RID: 155 RVA: 0x00004B54 File Offset: 0x00002D54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878536, RefRangeEnd = 878537, XrefRangeStart = 878532, XrefRangeEnd = 878536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonException.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004BA0 File Offset: 0x00002DA0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 878541, RefRangeEnd = 878548, XrefRangeStart = 878537, XrefRangeEnd = 878541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonException(string message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004C04 File Offset: 0x00002E04
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 878552, RefRangeEnd = 878555, XrefRangeStart = 878548, XrefRangeEnd = 878552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonException(string message, Exception innerException)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004C80 File Offset: 0x00002E80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878559, RefRangeEnd = 878560, XrefRangeStart = 878555, XrefRangeEnd = 878559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonException(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonException.NativeMethodInfoPtr__ctor_Public_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004D00 File Offset: 0x00002F00
		// Note: this type is marked as 'beforefieldinit'.
		static JsonException()
		{
			Il2CppClassPointerStore<JsonException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonException>.NativeClassPtr);
			JsonException.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonException>.NativeClassPtr, 100663356);
			JsonException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonException>.NativeClassPtr, 100663357);
			JsonException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonException>.NativeClassPtr, 100663358);
			JsonException.NativeMethodInfoPtr__ctor_Public_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonException>.NativeClassPtr, 100663359);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004D80 File Offset: 0x00002F80
		public JsonException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_SerializationInfo_StreamingContext_0;
	}
}
