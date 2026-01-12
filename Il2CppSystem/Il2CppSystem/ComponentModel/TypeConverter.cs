using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Globalization;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002EA RID: 746
	public class TypeConverter : Object
	{
		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06002B49 RID: 11081 RVA: 0x000D8CB0 File Offset: 0x000D6EB0
		public unsafe static bool UseCompatibleTypeConversion
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613296, XrefRangeEnd = 613299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_get_UseCompatibleTypeConversion_Private_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x000D8CF4 File Offset: 0x000D6EF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 613299, RefRangeEnd = 613301, XrefRangeStart = 613299, XrefRangeEnd = 613299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanConvertFrom(Type sourceType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_CanConvertFrom_Public_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x000D8D5C File Offset: 0x000D6F5C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 613308, RefRangeEnd = 613321, XrefRangeStart = 613301, XrefRangeEnd = 613308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_CanConvertFrom_Public_Virtual_New_Boolean_ITypeDescriptorContext_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x000D8DE8 File Offset: 0x000D6FE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613321, RefRangeEnd = 613322, XrefRangeStart = 613321, XrefRangeEnd = 613321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanConvertTo(Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_CanConvertTo_Public_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x000D8E50 File Offset: 0x000D7050
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 613329, RefRangeEnd = 613343, XrefRangeStart = 613322, XrefRangeEnd = 613329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_CanConvertTo_Public_Virtual_New_Boolean_ITypeDescriptorContext_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x000D8EDC File Offset: 0x000D70DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613343, XrefRangeEnd = 613347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ConvertFrom(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertFrom_Public_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x000D8F4C File Offset: 0x000D714C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 613351, RefRangeEnd = 613363, XrefRangeStart = 613347, XrefRangeEnd = 613351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_ConvertFrom_Public_Virtual_New_Object_ITypeDescriptorContext_CultureInfo_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x000D8FF4 File Offset: 0x000D71F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 613367, RefRangeEnd = 613369, XrefRangeStart = 613363, XrefRangeEnd = 613367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ConvertFromInvariantString(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertFromInvariantString_Public_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x000D9064 File Offset: 0x000D7264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613369, XrefRangeEnd = 613373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ConvertFromInvariantString(ITypeDescriptorContext context, string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertFromInvariantString_Public_Object_ITypeDescriptorContext_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x000D90EC File Offset: 0x000D72EC
		[CallerCount(0)]
		public unsafe Object ConvertFromString(string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertFromString_Public_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x000D915C File Offset: 0x000D735C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613373, XrefRangeEnd = 613377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ConvertFromString(ITypeDescriptorContext context, string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertFromString_Public_Object_ITypeDescriptorContext_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x000D91E4 File Offset: 0x000D73E4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 570081, RefRangeEnd = 570085, XrefRangeStart = 570081, XrefRangeEnd = 570085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ConvertFromString(ITypeDescriptorContext context, CultureInfo culture, string text)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertFromString_Public_Object_ITypeDescriptorContext_CultureInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x000D9284 File Offset: 0x000D7484
		[CallerCount(0)]
		public unsafe Object ConvertTo(Object value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertTo_Public_Object_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x000D930C File Offset: 0x000D750C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 613397, RefRangeEnd = 613403, XrefRangeStart = 613377, XrefRangeEnd = 613397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, Object value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_ConvertTo_Public_Virtual_New_Object_ITypeDescriptorContext_CultureInfo_Object_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x000D93CC File Offset: 0x000D75CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613403, XrefRangeEnd = 613408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ConvertToInvariantString(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertToInvariantString_Public_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x000D9430 File Offset: 0x000D7630
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613413, RefRangeEnd = 613414, XrefRangeStart = 613408, XrefRangeEnd = 613413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ConvertToInvariantString(ITypeDescriptorContext context, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertToInvariantString_Public_String_ITypeDescriptorContext_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x000D94AC File Offset: 0x000D76AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 613426, RefRangeEnd = 613429, XrefRangeStart = 613414, XrefRangeEnd = 613426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ConvertToString(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertToString_Public_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002B5A RID: 11098 RVA: 0x000D9510 File Offset: 0x000D7710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613429, XrefRangeEnd = 613441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ConvertToString(ITypeDescriptorContext context, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertToString_Public_String_ITypeDescriptorContext_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002B5B RID: 11099 RVA: 0x000D958C File Offset: 0x000D778C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 613449, RefRangeEnd = 613451, XrefRangeStart = 613441, XrefRangeEnd = 613449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ConvertToString(ITypeDescriptorContext context, CultureInfo culture, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_ConvertToString_Public_String_ITypeDescriptorContext_CultureInfo_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x000D9620 File Offset: 0x000D7820
		[CallerCount(0)]
		public unsafe Object CreateInstance(IDictionary propertyValues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyValues);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_CreateInstance_Public_Object_IDictionary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06002B5D RID: 11101 RVA: 0x000D9690 File Offset: 0x000D7890
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyValues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_CreateInstance_Public_Virtual_New_Object_ITypeDescriptorContext_IDictionary_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06002B5E RID: 11102 RVA: 0x000D9720 File Offset: 0x000D7920
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613477, RefRangeEnd = 613478, XrefRangeStart = 613451, XrefRangeEnd = 613477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception GetConvertFromException(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_GetConvertFromException_Protected_Exception_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06002B5F RID: 11103 RVA: 0x000D9790 File Offset: 0x000D7990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613478, XrefRangeEnd = 613509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Exception GetConvertToException(Object value, Type destinationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_GetConvertToException_Protected_Exception_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x000D9818 File Offset: 0x000D7A18
		[CallerCount(0)]
		public unsafe bool GetCreateInstanceSupported()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_GetCreateInstanceSupported_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B61 RID: 11105 RVA: 0x000D9868 File Offset: 0x000D7A68
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_GetCreateInstanceSupported_Public_Virtual_New_Boolean_ITypeDescriptorContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x000D98DC File Offset: 0x000D7ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613509, XrefRangeEnd = 613518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyDescriptorCollection GetProperties(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_GetProperties_Public_PropertyDescriptorCollection_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x000D994C File Offset: 0x000D7B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613518, XrefRangeEnd = 613527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_GetProperties_Public_PropertyDescriptorCollection_ITypeDescriptorContext_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
		}

		// Token: 0x06002B64 RID: 11108 RVA: 0x000D99D4 File Offset: 0x000D7BD4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, Object value, Il2CppReferenceArray<Attribute> attributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_GetProperties_Public_Virtual_New_PropertyDescriptorCollection_ITypeDescriptorContext_Object_Il2CppReferenceArray_1_Attribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x000D9A7C File Offset: 0x000D7C7C
		[CallerCount(0)]
		public unsafe bool GetPropertiesSupported()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_GetPropertiesSupported_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x000D9ACC File Offset: 0x000D7CCC
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_GetPropertiesSupported_Public_Virtual_New_Boolean_ITypeDescriptorContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x000D9B40 File Offset: 0x000D7D40
		[CallerCount(0)]
		public unsafe ICollection GetStandardValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_GetStandardValues_Public_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr3) : null;
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x000D9B98 File Offset: 0x000D7D98
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_GetStandardValues_Public_Virtual_New_StandardValuesCollection_ITypeDescriptorContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeConverter.StandardValuesCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x000D9C10 File Offset: 0x000D7E10
		[CallerCount(0)]
		public unsafe bool GetStandardValuesExclusive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_GetStandardValuesExclusive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x000D9C60 File Offset: 0x000D7E60
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_GetStandardValuesExclusive_Public_Virtual_New_Boolean_ITypeDescriptorContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x000D9CD4 File Offset: 0x000D7ED4
		[CallerCount(0)]
		public unsafe bool GetStandardValuesSupported()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_GetStandardValuesSupported_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x000D9D24 File Offset: 0x000D7F24
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_GetStandardValuesSupported_Public_Virtual_New_Boolean_ITypeDescriptorContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x000D9D98 File Offset: 0x000D7F98
		[CallerCount(0)]
		public unsafe bool IsValid(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_IsValid_Public_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x000D9E00 File Offset: 0x000D8000
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 613538, RefRangeEnd = 613539, XrefRangeStart = 613527, XrefRangeEnd = 613538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsValid(ITypeDescriptorContext context, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.NativeMethodInfoPtr_IsValid_Public_Virtual_New_Boolean_ITypeDescriptorContext_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x000D9E8C File Offset: 0x000D808C
		[CallerCount(0)]
		public unsafe PropertyDescriptorCollection SortProperties(PropertyDescriptorCollection props, Il2CppStringArray names)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(props);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(names);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr_SortProperties_Protected_PropertyDescriptorCollection_PropertyDescriptorCollection_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyDescriptorCollection>(intPtr3) : null;
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x000D9F14 File Offset: 0x000D8114
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TypeConverter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002B71 RID: 11121 RVA: 0x000D9F60 File Offset: 0x000D8160
		// Note: this type is marked as 'beforefieldinit'.
		static TypeConverter()
		{
			Il2CppClassPointerStore<TypeConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "TypeConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr);
			TypeConverter.NativeFieldInfoPtr_s_UseCompatibleTypeConverterBehavior = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, "s_UseCompatibleTypeConverterBehavior");
			TypeConverter.NativeFieldInfoPtr_useCompatibleTypeConversion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, "useCompatibleTypeConversion");
			TypeConverter.NativeMethodInfoPtr_get_UseCompatibleTypeConversion_Private_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668484);
			TypeConverter.NativeMethodInfoPtr_CanConvertFrom_Public_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668485);
			TypeConverter.NativeMethodInfoPtr_CanConvertFrom_Public_Virtual_New_Boolean_ITypeDescriptorContext_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668486);
			TypeConverter.NativeMethodInfoPtr_CanConvertTo_Public_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668487);
			TypeConverter.NativeMethodInfoPtr_CanConvertTo_Public_Virtual_New_Boolean_ITypeDescriptorContext_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668488);
			TypeConverter.NativeMethodInfoPtr_ConvertFrom_Public_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668489);
			TypeConverter.NativeMethodInfoPtr_ConvertFrom_Public_Virtual_New_Object_ITypeDescriptorContext_CultureInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668490);
			TypeConverter.NativeMethodInfoPtr_ConvertFromInvariantString_Public_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668491);
			TypeConverter.NativeMethodInfoPtr_ConvertFromInvariantString_Public_Object_ITypeDescriptorContext_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668492);
			TypeConverter.NativeMethodInfoPtr_ConvertFromString_Public_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668493);
			TypeConverter.NativeMethodInfoPtr_ConvertFromString_Public_Object_ITypeDescriptorContext_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668494);
			TypeConverter.NativeMethodInfoPtr_ConvertFromString_Public_Object_ITypeDescriptorContext_CultureInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668495);
			TypeConverter.NativeMethodInfoPtr_ConvertTo_Public_Object_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668496);
			TypeConverter.NativeMethodInfoPtr_ConvertTo_Public_Virtual_New_Object_ITypeDescriptorContext_CultureInfo_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668497);
			TypeConverter.NativeMethodInfoPtr_ConvertToInvariantString_Public_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668498);
			TypeConverter.NativeMethodInfoPtr_ConvertToInvariantString_Public_String_ITypeDescriptorContext_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668499);
			TypeConverter.NativeMethodInfoPtr_ConvertToString_Public_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668500);
			TypeConverter.NativeMethodInfoPtr_ConvertToString_Public_String_ITypeDescriptorContext_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668501);
			TypeConverter.NativeMethodInfoPtr_ConvertToString_Public_String_ITypeDescriptorContext_CultureInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668502);
			TypeConverter.NativeMethodInfoPtr_CreateInstance_Public_Object_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668503);
			TypeConverter.NativeMethodInfoPtr_CreateInstance_Public_Virtual_New_Object_ITypeDescriptorContext_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668504);
			TypeConverter.NativeMethodInfoPtr_GetConvertFromException_Protected_Exception_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668505);
			TypeConverter.NativeMethodInfoPtr_GetConvertToException_Protected_Exception_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668506);
			TypeConverter.NativeMethodInfoPtr_GetCreateInstanceSupported_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668507);
			TypeConverter.NativeMethodInfoPtr_GetCreateInstanceSupported_Public_Virtual_New_Boolean_ITypeDescriptorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668508);
			TypeConverter.NativeMethodInfoPtr_GetProperties_Public_PropertyDescriptorCollection_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668509);
			TypeConverter.NativeMethodInfoPtr_GetProperties_Public_PropertyDescriptorCollection_ITypeDescriptorContext_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668510);
			TypeConverter.NativeMethodInfoPtr_GetProperties_Public_Virtual_New_PropertyDescriptorCollection_ITypeDescriptorContext_Object_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668511);
			TypeConverter.NativeMethodInfoPtr_GetPropertiesSupported_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668512);
			TypeConverter.NativeMethodInfoPtr_GetPropertiesSupported_Public_Virtual_New_Boolean_ITypeDescriptorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668513);
			TypeConverter.NativeMethodInfoPtr_GetStandardValues_Public_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668514);
			TypeConverter.NativeMethodInfoPtr_GetStandardValues_Public_Virtual_New_StandardValuesCollection_ITypeDescriptorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668515);
			TypeConverter.NativeMethodInfoPtr_GetStandardValuesExclusive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668516);
			TypeConverter.NativeMethodInfoPtr_GetStandardValuesExclusive_Public_Virtual_New_Boolean_ITypeDescriptorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668517);
			TypeConverter.NativeMethodInfoPtr_GetStandardValuesSupported_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668518);
			TypeConverter.NativeMethodInfoPtr_GetStandardValuesSupported_Public_Virtual_New_Boolean_ITypeDescriptorContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668519);
			TypeConverter.NativeMethodInfoPtr_IsValid_Public_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668520);
			TypeConverter.NativeMethodInfoPtr_IsValid_Public_Virtual_New_Boolean_ITypeDescriptorContext_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668521);
			TypeConverter.NativeMethodInfoPtr_SortProperties_Protected_PropertyDescriptorCollection_PropertyDescriptorCollection_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668522);
			TypeConverter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, 100668523);
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x0000257C File Offset: 0x0000077C
		public TypeConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06002B73 RID: 11123 RVA: 0x000DA2D8 File Offset: 0x000D84D8
		// (set) Token: 0x06002B74 RID: 11124 RVA: 0x000DA2F8 File Offset: 0x000D84F8
		public unsafe static string s_UseCompatibleTypeConverterBehavior
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeConverter.NativeFieldInfoPtr_s_UseCompatibleTypeConverterBehavior, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeConverter.NativeFieldInfoPtr_s_UseCompatibleTypeConverterBehavior, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06002B75 RID: 11125 RVA: 0x000DA310 File Offset: 0x000D8510
		// (set) Token: 0x06002B76 RID: 11126 RVA: 0x000DA32E File Offset: 0x000D852E
		public unsafe static bool useCompatibleTypeConversion
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TypeConverter.NativeFieldInfoPtr_useCompatibleTypeConversion, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeConverter.NativeFieldInfoPtr_useCompatibleTypeConversion, (void*)(&value));
			}
		}

		// Token: 0x040021E9 RID: 8681
		private static readonly IntPtr NativeFieldInfoPtr_s_UseCompatibleTypeConverterBehavior;

		// Token: 0x040021EA RID: 8682
		private static readonly IntPtr NativeFieldInfoPtr_useCompatibleTypeConversion;

		// Token: 0x040021EB RID: 8683
		private static readonly IntPtr NativeMethodInfoPtr_get_UseCompatibleTypeConversion_Private_Static_get_Boolean_0;

		// Token: 0x040021EC RID: 8684
		private static readonly IntPtr NativeMethodInfoPtr_CanConvertFrom_Public_Boolean_Type_0;

		// Token: 0x040021ED RID: 8685
		private static readonly IntPtr NativeMethodInfoPtr_CanConvertFrom_Public_Virtual_New_Boolean_ITypeDescriptorContext_Type_0;

		// Token: 0x040021EE RID: 8686
		private static readonly IntPtr NativeMethodInfoPtr_CanConvertTo_Public_Boolean_Type_0;

		// Token: 0x040021EF RID: 8687
		private static readonly IntPtr NativeMethodInfoPtr_CanConvertTo_Public_Virtual_New_Boolean_ITypeDescriptorContext_Type_0;

		// Token: 0x040021F0 RID: 8688
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFrom_Public_Object_Object_0;

		// Token: 0x040021F1 RID: 8689
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFrom_Public_Virtual_New_Object_ITypeDescriptorContext_CultureInfo_Object_0;

		// Token: 0x040021F2 RID: 8690
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFromInvariantString_Public_Object_String_0;

		// Token: 0x040021F3 RID: 8691
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFromInvariantString_Public_Object_ITypeDescriptorContext_String_0;

		// Token: 0x040021F4 RID: 8692
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFromString_Public_Object_String_0;

		// Token: 0x040021F5 RID: 8693
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFromString_Public_Object_ITypeDescriptorContext_String_0;

		// Token: 0x040021F6 RID: 8694
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFromString_Public_Object_ITypeDescriptorContext_CultureInfo_String_0;

		// Token: 0x040021F7 RID: 8695
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTo_Public_Object_Object_Type_0;

		// Token: 0x040021F8 RID: 8696
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTo_Public_Virtual_New_Object_ITypeDescriptorContext_CultureInfo_Object_Type_0;

		// Token: 0x040021F9 RID: 8697
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToInvariantString_Public_String_Object_0;

		// Token: 0x040021FA RID: 8698
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToInvariantString_Public_String_ITypeDescriptorContext_Object_0;

		// Token: 0x040021FB RID: 8699
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToString_Public_String_Object_0;

		// Token: 0x040021FC RID: 8700
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToString_Public_String_ITypeDescriptorContext_Object_0;

		// Token: 0x040021FD RID: 8701
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToString_Public_String_ITypeDescriptorContext_CultureInfo_Object_0;

		// Token: 0x040021FE RID: 8702
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Public_Object_IDictionary_0;

		// Token: 0x040021FF RID: 8703
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstance_Public_Virtual_New_Object_ITypeDescriptorContext_IDictionary_0;

		// Token: 0x04002200 RID: 8704
		private static readonly IntPtr NativeMethodInfoPtr_GetConvertFromException_Protected_Exception_Object_0;

		// Token: 0x04002201 RID: 8705
		private static readonly IntPtr NativeMethodInfoPtr_GetConvertToException_Protected_Exception_Object_Type_0;

		// Token: 0x04002202 RID: 8706
		private static readonly IntPtr NativeMethodInfoPtr_GetCreateInstanceSupported_Public_Boolean_0;

		// Token: 0x04002203 RID: 8707
		private static readonly IntPtr NativeMethodInfoPtr_GetCreateInstanceSupported_Public_Virtual_New_Boolean_ITypeDescriptorContext_0;

		// Token: 0x04002204 RID: 8708
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_PropertyDescriptorCollection_Object_0;

		// Token: 0x04002205 RID: 8709
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_PropertyDescriptorCollection_ITypeDescriptorContext_Object_0;

		// Token: 0x04002206 RID: 8710
		private static readonly IntPtr NativeMethodInfoPtr_GetProperties_Public_Virtual_New_PropertyDescriptorCollection_ITypeDescriptorContext_Object_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x04002207 RID: 8711
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertiesSupported_Public_Boolean_0;

		// Token: 0x04002208 RID: 8712
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertiesSupported_Public_Virtual_New_Boolean_ITypeDescriptorContext_0;

		// Token: 0x04002209 RID: 8713
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardValues_Public_ICollection_0;

		// Token: 0x0400220A RID: 8714
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardValues_Public_Virtual_New_StandardValuesCollection_ITypeDescriptorContext_0;

		// Token: 0x0400220B RID: 8715
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardValuesExclusive_Public_Boolean_0;

		// Token: 0x0400220C RID: 8716
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardValuesExclusive_Public_Virtual_New_Boolean_ITypeDescriptorContext_0;

		// Token: 0x0400220D RID: 8717
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardValuesSupported_Public_Boolean_0;

		// Token: 0x0400220E RID: 8718
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardValuesSupported_Public_Virtual_New_Boolean_ITypeDescriptorContext_0;

		// Token: 0x0400220F RID: 8719
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_Object_0;

		// Token: 0x04002210 RID: 8720
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_New_Boolean_ITypeDescriptorContext_Object_0;

		// Token: 0x04002211 RID: 8721
		private static readonly IntPtr NativeMethodInfoPtr_SortProperties_Protected_PropertyDescriptorCollection_PropertyDescriptorCollection_Il2CppStringArray_0;

		// Token: 0x04002212 RID: 8722
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020002EB RID: 747
		public class SimplePropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06002B77 RID: 11127 RVA: 0x000DA340 File Offset: 0x000D8540
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613215, XrefRangeEnd = 613221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SimplePropertyDescriptor(Type componentType, string name, Type propertyType)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentType);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_Type_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002B78 RID: 11128 RVA: 0x000DA3D4 File Offset: 0x000D85D4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 613224, RefRangeEnd = 613226, XrefRangeStart = 613221, XrefRangeEnd = 613224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SimplePropertyDescriptor(Type componentType, string name, Type propertyType, Il2CppReferenceArray<Attribute> attributes)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(componentType);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyType);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_Type_String_Type_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000D79 RID: 3449
			// (get) Token: 0x06002B79 RID: 11129 RVA: 0x000DA480 File Offset: 0x000D8680
			public unsafe override Type ComponentType
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x17000D7A RID: 3450
			// (get) Token: 0x06002B7A RID: 11130 RVA: 0x000DA4E4 File Offset: 0x000D86E4
			public unsafe override bool IsReadOnly
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613226, XrefRangeEnd = 613232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000D7B RID: 3451
			// (get) Token: 0x06002B7B RID: 11131 RVA: 0x000DA540 File Offset: 0x000D8740
			public unsafe override Type PropertyType
			{
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x06002B7C RID: 11132 RVA: 0x000DA5A4 File Offset: 0x000D87A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613232, XrefRangeEnd = 613240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool CanResetValue(Object component)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002B7D RID: 11133 RVA: 0x000DA618 File Offset: 0x000D8818
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613240, XrefRangeEnd = 613248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void ResetValue(Object component)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002B7E RID: 11134 RVA: 0x000DA67C File Offset: 0x000D887C
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool ShouldSerializeValue(Object component)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002B7F RID: 11135 RVA: 0x000DA6F0 File Offset: 0x000D88F0
			// Note: this type is marked as 'beforefieldinit'.
			static SimplePropertyDescriptor()
			{
				Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, "SimplePropertyDescriptor");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr);
				TypeConverter.SimplePropertyDescriptor.NativeFieldInfoPtr_componentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, "componentType");
				TypeConverter.SimplePropertyDescriptor.NativeFieldInfoPtr_propertyType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, "propertyType");
				TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_Type_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, 100668524);
				TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr__ctor_Protected_Void_Type_String_Type_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, 100668525);
				TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, 100668526);
				TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, 100668527);
				TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, 100668528);
				TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, 100668529);
				TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, 100668530);
				TypeConverter.SimplePropertyDescriptor.NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.SimplePropertyDescriptor>.NativeClassPtr, 100668531);
			}

			// Token: 0x06002B80 RID: 11136 RVA: 0x000C9768 File Offset: 0x000C7968
			public SimplePropertyDescriptor(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D77 RID: 3447
			// (get) Token: 0x06002B81 RID: 11137 RVA: 0x000DA7E4 File Offset: 0x000D89E4
			// (set) Token: 0x06002B82 RID: 11138 RVA: 0x000DA818 File Offset: 0x000D8A18
			public unsafe Type componentType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeConverter.SimplePropertyDescriptor.NativeFieldInfoPtr_componentType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeConverter.SimplePropertyDescriptor.NativeFieldInfoPtr_componentType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D78 RID: 3448
			// (get) Token: 0x06002B83 RID: 11139 RVA: 0x000DA840 File Offset: 0x000D8A40
			// (set) Token: 0x06002B84 RID: 11140 RVA: 0x000DA874 File Offset: 0x000D8A74
			public unsafe Type propertyType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeConverter.SimplePropertyDescriptor.NativeFieldInfoPtr_propertyType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeConverter.SimplePropertyDescriptor.NativeFieldInfoPtr_propertyType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002213 RID: 8723
			private static readonly IntPtr NativeFieldInfoPtr_componentType;

			// Token: 0x04002214 RID: 8724
			private static readonly IntPtr NativeFieldInfoPtr_propertyType;

			// Token: 0x04002215 RID: 8725
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Type_String_Type_0;

			// Token: 0x04002216 RID: 8726
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Type_String_Type_Il2CppReferenceArray_1_Attribute_0;

			// Token: 0x04002217 RID: 8727
			private static readonly IntPtr NativeMethodInfoPtr_get_ComponentType_Public_Virtual_get_Type_0;

			// Token: 0x04002218 RID: 8728
			private static readonly IntPtr NativeMethodInfoPtr_get_IsReadOnly_Public_Virtual_get_Boolean_0;

			// Token: 0x04002219 RID: 8729
			private static readonly IntPtr NativeMethodInfoPtr_get_PropertyType_Public_Virtual_get_Type_0;

			// Token: 0x0400221A RID: 8730
			private static readonly IntPtr NativeMethodInfoPtr_CanResetValue_Public_Virtual_Boolean_Object_0;

			// Token: 0x0400221B RID: 8731
			private static readonly IntPtr NativeMethodInfoPtr_ResetValue_Public_Virtual_Void_Object_0;

			// Token: 0x0400221C RID: 8732
			private static readonly IntPtr NativeMethodInfoPtr_ShouldSerializeValue_Public_Virtual_Boolean_Object_0;
		}

		// Token: 0x020002EC RID: 748
		public class StandardValuesCollection : Object
		{
			// Token: 0x06002B85 RID: 11141 RVA: 0x000DA89C File Offset: 0x000D8A9C
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 613256, RefRangeEnd = 613263, XrefRangeStart = 613248, XrefRangeEnd = 613256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StandardValuesCollection(ICollection values)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(values);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr__ctor_Public_Void_ICollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000D7E RID: 3454
			// (get) Token: 0x06002B86 RID: 11142 RVA: 0x000DA900 File Offset: 0x000D8B00
			public unsafe int Count
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 613268, RefRangeEnd = 613269, XrefRangeStart = 613263, XrefRangeEnd = 613268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000D7F RID: 3455
			public unsafe Object this[int index]
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613269, XrefRangeEnd = 613286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
					}
				}
			}

			// Token: 0x06002B88 RID: 11144 RVA: 0x000DA9B8 File Offset: 0x000D8BB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 613286, XrefRangeEnd = 613289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CopyTo(Array array, int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002B89 RID: 11145 RVA: 0x000DAA24 File Offset: 0x000D8C24
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 613293, RefRangeEnd = 613296, XrefRangeStart = 613289, XrefRangeEnd = 613293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x17000D80 RID: 3456
			// (get) Token: 0x06002B8A RID: 11146 RVA: 0x000DAA7C File Offset: 0x000D8C7C
			public unsafe virtual int System.Collections.ICollection.Count
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 613268, RefRangeEnd = 613269, XrefRangeStart = 613268, XrefRangeEnd = 613269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_Count_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000D81 RID: 3457
			// (get) Token: 0x06002B8B RID: 11147 RVA: 0x000DAACC File Offset: 0x000D8CCC
			public unsafe virtual bool System.Collections.ICollection.IsSynchronized
			{
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000D82 RID: 3458
			// (get) Token: 0x06002B8C RID: 11148 RVA: 0x000DAB1C File Offset: 0x000D8D1C
			public unsafe virtual Object System.Collections.ICollection.SyncRoot
			{
				[CallerCount(113)]
				[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06002B8D RID: 11149 RVA: 0x000DAB74 File Offset: 0x000D8D74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void System_Collections_ICollection_CopyTo(Array array, int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002B8E RID: 11150 RVA: 0x000DABE0 File Offset: 0x000D8DE0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 613293, RefRangeEnd = 613296, XrefRangeStart = 613293, XrefRangeEnd = 613296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06002B8F RID: 11151 RVA: 0x000DAC38 File Offset: 0x000D8E38
			// Note: this type is marked as 'beforefieldinit'.
			static StandardValuesCollection()
			{
				Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeConverter>.NativeClassPtr, "StandardValuesCollection");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr);
				TypeConverter.StandardValuesCollection.NativeFieldInfoPtr_values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, "values");
				TypeConverter.StandardValuesCollection.NativeFieldInfoPtr_valueArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, "valueArray");
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr__ctor_Public_Void_ICollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668532);
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668533);
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668534);
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668535);
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668536);
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_Count_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668537);
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668538);
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668539);
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668540);
				TypeConverter.StandardValuesCollection.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeConverter.StandardValuesCollection>.NativeClassPtr, 100668541);
			}

			// Token: 0x06002B90 RID: 11152 RVA: 0x0000257C File Offset: 0x0000077C
			public StandardValuesCollection(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000D7C RID: 3452
			// (get) Token: 0x06002B91 RID: 11153 RVA: 0x000DAD54 File Offset: 0x000D8F54
			// (set) Token: 0x06002B92 RID: 11154 RVA: 0x000DAD88 File Offset: 0x000D8F88
			public unsafe ICollection values
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeConverter.StandardValuesCollection.NativeFieldInfoPtr_values);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeConverter.StandardValuesCollection.NativeFieldInfoPtr_values), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000D7D RID: 3453
			// (get) Token: 0x06002B93 RID: 11155 RVA: 0x000DADB0 File Offset: 0x000D8FB0
			// (set) Token: 0x06002B94 RID: 11156 RVA: 0x000DADE4 File Offset: 0x000D8FE4
			public unsafe Array valueArray
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeConverter.StandardValuesCollection.NativeFieldInfoPtr_valueArray);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Array>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeConverter.StandardValuesCollection.NativeFieldInfoPtr_valueArray), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400221D RID: 8733
			private static readonly IntPtr NativeFieldInfoPtr_values;

			// Token: 0x0400221E RID: 8734
			private static readonly IntPtr NativeFieldInfoPtr_valueArray;

			// Token: 0x0400221F RID: 8735
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ICollection_0;

			// Token: 0x04002220 RID: 8736
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

			// Token: 0x04002221 RID: 8737
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Object_Int32_0;

			// Token: 0x04002222 RID: 8738
			private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Array_Int32_0;

			// Token: 0x04002223 RID: 8739
			private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_IEnumerator_0;

			// Token: 0x04002224 RID: 8740
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_Count_Private_Virtual_Final_New_get_Int32_0;

			// Token: 0x04002225 RID: 8741
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_IsSynchronized_Private_Virtual_Final_New_get_Boolean_0;

			// Token: 0x04002226 RID: 8742
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_get_SyncRoot_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04002227 RID: 8743
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_ICollection_CopyTo_Private_Virtual_Final_New_Void_Array_Int32_0;

			// Token: 0x04002228 RID: 8744
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
