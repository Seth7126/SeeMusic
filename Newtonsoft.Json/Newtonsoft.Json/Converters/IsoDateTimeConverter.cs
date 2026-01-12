using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Globalization;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200012E RID: 302
	public class IsoDateTimeConverter : DateTimeConverterBase
	{
		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x00057AC8 File Offset: 0x00055CC8
		// (set) Token: 0x06000F79 RID: 3961 RVA: 0x00057B18 File Offset: 0x00055D18
		public unsafe DateTimeStyles DateTimeStyles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsoDateTimeConverter.NativeMethodInfoPtr_get_DateTimeStyles_Public_get_DateTimeStyles_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsoDateTimeConverter.NativeMethodInfoPtr_set_DateTimeStyles_Public_set_Void_DateTimeStyles_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x00057B6C File Offset: 0x00055D6C
		// (set) Token: 0x06000F7B RID: 3963 RVA: 0x00057BB8 File Offset: 0x00055DB8
		public unsafe string DateTimeFormat
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899101, XrefRangeEnd = 899103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsoDateTimeConverter.NativeMethodInfoPtr_get_DateTimeFormat_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899103, XrefRangeEnd = 899106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsoDateTimeConverter.NativeMethodInfoPtr_set_DateTimeFormat_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x00057C14 File Offset: 0x00055E14
		// (set) Token: 0x06000F7D RID: 3965 RVA: 0x00057C6C File Offset: 0x00055E6C
		public unsafe CultureInfo Culture
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 899110, RefRangeEnd = 899114, XrefRangeStart = 899106, XrefRangeEnd = 899110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsoDateTimeConverter.NativeMethodInfoPtr_get_Culture_Public_get_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsoDateTimeConverter.NativeMethodInfoPtr_set_Culture_Public_set_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00057CC8 File Offset: 0x00055EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899114, XrefRangeEnd = 899144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteJson(JsonWriter writer, Object value, JsonSerializer serializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IsoDateTimeConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00057D5C File Offset: 0x00055F5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899144, XrefRangeEnd = 899185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ReadJson(JsonReader reader, Type objectType, Object existingValue, JsonSerializer serializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(existingValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IsoDateTimeConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x00057E1C File Offset: 0x0005601C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899185, XrefRangeEnd = 899186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IsoDateTimeConverter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsoDateTimeConverter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x00057E68 File Offset: 0x00056068
		// Note: this type is marked as 'beforefieldinit'.
		static IsoDateTimeConverter()
		{
			Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "IsoDateTimeConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr);
			IsoDateTimeConverter.NativeFieldInfoPtr_DefaultDateTimeFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, "DefaultDateTimeFormat");
			IsoDateTimeConverter.NativeFieldInfoPtr__dateTimeStyles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, "_dateTimeStyles");
			IsoDateTimeConverter.NativeFieldInfoPtr__dateTimeFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, "_dateTimeFormat");
			IsoDateTimeConverter.NativeFieldInfoPtr__culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, "_culture");
			IsoDateTimeConverter.NativeMethodInfoPtr_get_DateTimeStyles_Public_get_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, 100665418);
			IsoDateTimeConverter.NativeMethodInfoPtr_set_DateTimeStyles_Public_set_Void_DateTimeStyles_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, 100665419);
			IsoDateTimeConverter.NativeMethodInfoPtr_get_DateTimeFormat_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, 100665420);
			IsoDateTimeConverter.NativeMethodInfoPtr_set_DateTimeFormat_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, 100665421);
			IsoDateTimeConverter.NativeMethodInfoPtr_get_Culture_Public_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, 100665422);
			IsoDateTimeConverter.NativeMethodInfoPtr_set_Culture_Public_set_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, 100665423);
			IsoDateTimeConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, 100665424);
			IsoDateTimeConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, 100665425);
			IsoDateTimeConverter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsoDateTimeConverter>.NativeClassPtr, 100665426);
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00057F9C File Offset: 0x0005619C
		public IsoDateTimeConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x00057FA8 File Offset: 0x000561A8
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x00057FC8 File Offset: 0x000561C8
		public unsafe static string DefaultDateTimeFormat
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IsoDateTimeConverter.NativeFieldInfoPtr_DefaultDateTimeFormat, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IsoDateTimeConverter.NativeFieldInfoPtr_DefaultDateTimeFormat, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x00057FE0 File Offset: 0x000561E0
		// (set) Token: 0x06000F86 RID: 3974 RVA: 0x00058008 File Offset: 0x00056208
		public unsafe DateTimeStyles _dateTimeStyles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsoDateTimeConverter.NativeFieldInfoPtr__dateTimeStyles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsoDateTimeConverter.NativeFieldInfoPtr__dateTimeStyles)) = value;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0005802C File Offset: 0x0005622C
		// (set) Token: 0x06000F88 RID: 3976 RVA: 0x00058055 File Offset: 0x00056255
		public unsafe string _dateTimeFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsoDateTimeConverter.NativeFieldInfoPtr__dateTimeFormat);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsoDateTimeConverter.NativeFieldInfoPtr__dateTimeFormat), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x0005807C File Offset: 0x0005627C
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x000580B0 File Offset: 0x000562B0
		public unsafe CultureInfo _culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsoDateTimeConverter.NativeFieldInfoPtr__culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IsoDateTimeConverter.NativeFieldInfoPtr__culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BE7 RID: 3047
		private static readonly IntPtr NativeFieldInfoPtr_DefaultDateTimeFormat;

		// Token: 0x04000BE8 RID: 3048
		private static readonly IntPtr NativeFieldInfoPtr__dateTimeStyles;

		// Token: 0x04000BE9 RID: 3049
		private static readonly IntPtr NativeFieldInfoPtr__dateTimeFormat;

		// Token: 0x04000BEA RID: 3050
		private static readonly IntPtr NativeFieldInfoPtr__culture;

		// Token: 0x04000BEB RID: 3051
		private static readonly IntPtr NativeMethodInfoPtr_get_DateTimeStyles_Public_get_DateTimeStyles_0;

		// Token: 0x04000BEC RID: 3052
		private static readonly IntPtr NativeMethodInfoPtr_set_DateTimeStyles_Public_set_Void_DateTimeStyles_0;

		// Token: 0x04000BED RID: 3053
		private static readonly IntPtr NativeMethodInfoPtr_get_DateTimeFormat_Public_get_String_0;

		// Token: 0x04000BEE RID: 3054
		private static readonly IntPtr NativeMethodInfoPtr_set_DateTimeFormat_Public_set_Void_String_0;

		// Token: 0x04000BEF RID: 3055
		private static readonly IntPtr NativeMethodInfoPtr_get_Culture_Public_get_CultureInfo_0;

		// Token: 0x04000BF0 RID: 3056
		private static readonly IntPtr NativeMethodInfoPtr_set_Culture_Public_set_Void_CultureInfo_0;

		// Token: 0x04000BF1 RID: 3057
		private static readonly IntPtr NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0;

		// Token: 0x04000BF2 RID: 3058
		private static readonly IntPtr NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0;

		// Token: 0x04000BF3 RID: 3059
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
