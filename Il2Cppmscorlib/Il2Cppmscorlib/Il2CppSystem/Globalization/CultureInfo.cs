using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Globalization
{
	// Token: 0x02000697 RID: 1687
	[Serializable]
	public class CultureInfo : Object
	{
		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x060051C0 RID: 20928 RVA: 0x001BA3A4 File Offset: 0x001B85A4
		public unsafe CultureData _cultureData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get__cultureData_Internal_get_CultureData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureData>(intPtr3) : null;
			}
		}

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x060051C1 RID: 20929 RVA: 0x001BA3FC File Offset: 0x001B85FC
		public unsafe bool _isInherited
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get__isInherited_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x060051C2 RID: 20930 RVA: 0x001BA44C File Offset: 0x001B864C
		public unsafe static CultureInfo InvariantCulture
		{
			[CallerCount(884)]
			[CachedScanResults(RefRangeStart = 1353258, RefRangeEnd = 1354142, XrefRangeStart = 1353253, XrefRangeEnd = 1353258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_InvariantCulture_Public_Static_get_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x060051C3 RID: 20931 RVA: 0x001BA494 File Offset: 0x001B8694
		public unsafe static CultureInfo CurrentCulture
		{
			[CallerCount(131)]
			[CachedScanResults(RefRangeStart = 1354145, RefRangeEnd = 1354276, XrefRangeStart = 1354142, XrefRangeEnd = 1354145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_CurrentCulture_Public_Static_get_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x060051C4 RID: 20932 RVA: 0x001BA4DC File Offset: 0x001B86DC
		public unsafe static CultureInfo CurrentUICulture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354276, XrefRangeEnd = 1354279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_CurrentUICulture_Public_Static_get_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060051C5 RID: 20933 RVA: 0x001BA524 File Offset: 0x001B8724
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1354308, RefRangeEnd = 1354311, XrefRangeStart = 1354279, XrefRangeEnd = 1354308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureInfo ConstructCurrentCulture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_ConstructCurrentCulture_Internal_Static_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
		}

		// Token: 0x060051C6 RID: 20934 RVA: 0x001BA56C File Offset: 0x001B876C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354311, XrefRangeEnd = 1354315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureInfo ConstructCurrentUICulture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_ConstructCurrentUICulture_Internal_Static_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
		}

		// Token: 0x17001484 RID: 5252
		// (get) Token: 0x060051C7 RID: 20935 RVA: 0x001BA5B4 File Offset: 0x001B87B4
		public unsafe string Territory
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_Territory_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x060051C8 RID: 20936 RVA: 0x001BA600 File Offset: 0x001B8800
		public unsafe string _name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get__name_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x060051C9 RID: 20937 RVA: 0x001BA64C File Offset: 0x001B884C
		public unsafe virtual int prop_Int32_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_LCID_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x060051CA RID: 20938 RVA: 0x001BA6A8 File Offset: 0x001B88A8
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x060051CB RID: 20939 RVA: 0x001BA700 File Offset: 0x001B8900
		public unsafe virtual Calendar Calendar
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354315, XrefRangeEnd = 1354321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_Calendar_Public_Virtual_New_get_Calendar_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr3) : null;
			}
		}

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x060051CC RID: 20940 RVA: 0x001BA764 File Offset: 0x001B8964
		public unsafe virtual CultureInfo Parent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354321, XrefRangeEnd = 1354330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_Parent_Public_Virtual_New_get_CultureInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x060051CD RID: 20941 RVA: 0x001BA7C8 File Offset: 0x001B89C8
		public unsafe virtual TextInfo TextInfo
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354330, XrefRangeEnd = 1354344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_TextInfo_Public_Virtual_New_get_TextInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x060051CE RID: 20942 RVA: 0x001BA82C File Offset: 0x001B8A2C
		public unsafe virtual string TwoLetterISOLanguageName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354344, XrefRangeEnd = 1354345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_TwoLetterISOLanguageName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060051CF RID: 20943 RVA: 0x001BA884 File Offset: 0x001B8A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354345, XrefRangeEnd = 1354356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060051D0 RID: 20944 RVA: 0x001BA8E8 File Offset: 0x001B8AE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354356, XrefRangeEnd = 1354359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060051D1 RID: 20945 RVA: 0x001BA95C File Offset: 0x001B8B5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1354382, RefRangeEnd = 1354383, XrefRangeStart = 1354359, XrefRangeEnd = 1354382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<CultureInfo> GetCultures(CultureTypes types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref types;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_GetCultures_Public_Static_Il2CppReferenceArray_1_CultureInfo_CultureTypes_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CultureInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x060051D2 RID: 20946 RVA: 0x001BA9B8 File Offset: 0x001B8BB8
		[CallerCount(0)]
		public unsafe CultureInfo.Data GetTextInfoData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_GetTextInfoData_Private_Data_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060051D3 RID: 20947 RVA: 0x001BAA08 File Offset: 0x001B8C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354383, XrefRangeEnd = 1354384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060051D4 RID: 20948 RVA: 0x001BAA64 File Offset: 0x001B8C64
		[CallerCount(0)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x060051D5 RID: 20949 RVA: 0x001BAABC File Offset: 0x001B8CBC
		public unsafe virtual CompareInfo CompareInfo
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354384, XrefRangeEnd = 1354398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_CompareInfo_Public_Virtual_New_get_CompareInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr3) : null;
			}
		}

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x060051D6 RID: 20950 RVA: 0x001BAB20 File Offset: 0x001B8D20
		public unsafe virtual bool IsNeutralCulture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354398, XrefRangeEnd = 1354399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_IsNeutralCulture_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060051D7 RID: 20951 RVA: 0x001BAB7C File Offset: 0x001B8D7C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNeutral()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_CheckNeutral_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x060051D8 RID: 20952 RVA: 0x001BABC0 File Offset: 0x001B8DC0
		// (set) Token: 0x060051D9 RID: 20953 RVA: 0x001BAC24 File Offset: 0x001B8E24
		public unsafe virtual NumberFormatInfo NumberFormat
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354399, XrefRangeEnd = 1354407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_NumberFormat_Public_Virtual_New_get_NumberFormatInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NumberFormatInfo>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354407, XrefRangeEnd = 1354424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_set_NumberFormat_Public_Virtual_New_set_Void_NumberFormatInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x060051DA RID: 20954 RVA: 0x001BAC88 File Offset: 0x001B8E88
		// (set) Token: 0x060051DB RID: 20955 RVA: 0x001BACEC File Offset: 0x001B8EEC
		public unsafe virtual DateTimeFormatInfo DateTimeFormat
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354424, XrefRangeEnd = 1354445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_DateTimeFormat_Public_Virtual_New_get_DateTimeFormatInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354445, XrefRangeEnd = 1354462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_set_DateTimeFormat_Public_Virtual_New_set_Void_DateTimeFormatInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x060051DC RID: 20956 RVA: 0x001BAD50 File Offset: 0x001B8F50
		public unsafe virtual string EnglishName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354462, XrefRangeEnd = 1354463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_get_EnglishName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060051DD RID: 20957 RVA: 0x001BADA8 File Offset: 0x001B8FA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354463, XrefRangeEnd = 1354477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetFormat(Type formatType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(formatType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CultureInfo.NativeMethodInfoPtr_GetFormat_Public_Virtual_New_Object_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060051DE RID: 20958 RVA: 0x001BAE20 File Offset: 0x001B9020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354477, XrefRangeEnd = 1354478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Construct()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_Construct_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060051DF RID: 20959 RVA: 0x001BAE64 File Offset: 0x001B9064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354478, XrefRangeEnd = 1354479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool construct_internal_locale_from_lcid(int lcid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lcid;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_construct_internal_locale_from_lcid_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060051E0 RID: 20960 RVA: 0x001BAEC8 File Offset: 0x001B90C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354479, XrefRangeEnd = 1354480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool construct_internal_locale_from_name(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_construct_internal_locale_from_name_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060051E1 RID: 20961 RVA: 0x001BAF30 File Offset: 0x001B9130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354480, XrefRangeEnd = 1354481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string get_current_locale_name()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_current_locale_name_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060051E2 RID: 20962 RVA: 0x001BAF6C File Offset: 0x001B916C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354481, XrefRangeEnd = 1354482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<CultureInfo> internal_get_cultures(bool neutral, bool specific, bool installed)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref neutral;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref specific;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref installed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_internal_get_cultures_Private_Static_Il2CppReferenceArray_1_CultureInfo_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CultureInfo>>(intPtr3) : null;
		}

		// Token: 0x060051E3 RID: 20963 RVA: 0x001BAFEC File Offset: 0x001B91EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1354514, RefRangeEnd = 1354515, XrefRangeStart = 1354482, XrefRangeEnd = 1354514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConstructInvariant(bool read_only)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref read_only;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_ConstructInvariant_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060051E4 RID: 20964 RVA: 0x001BB040 File Offset: 0x001B9240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354515, XrefRangeEnd = 1354519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextInfo CreateTextInfo(bool readOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readOnly;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_CreateTextInfo_Private_TextInfo_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060051E5 RID: 20965 RVA: 0x001BB0A8 File Offset: 0x001B92A8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1354520, RefRangeEnd = 1354524, XrefRangeStart = 1354519, XrefRangeEnd = 1354520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureInfo(int culture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref culture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060051E6 RID: 20966 RVA: 0x001BB108 File Offset: 0x001B9308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354524, XrefRangeEnd = 1354525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureInfo(int culture, bool useUserOverride)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref culture;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useUserOverride;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060051E7 RID: 20967 RVA: 0x001BB178 File Offset: 0x001B9378
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1354534, RefRangeEnd = 1354539, XrefRangeStart = 1354525, XrefRangeEnd = 1354534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureInfo(int culture, bool useUserOverride, bool read_only)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref culture;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useUserOverride;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref read_only;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060051E8 RID: 20968 RVA: 0x001BB1FC File Offset: 0x001B93FC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1354540, RefRangeEnd = 1354548, XrefRangeStart = 1354539, XrefRangeEnd = 1354540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureInfo(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060051E9 RID: 20969 RVA: 0x001BB260 File Offset: 0x001B9460
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1354549, RefRangeEnd = 1354557, XrefRangeStart = 1354548, XrefRangeEnd = 1354549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureInfo(string name, bool useUserOverride)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useUserOverride;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060051EA RID: 20970 RVA: 0x001BB2D8 File Offset: 0x001B94D8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1354575, RefRangeEnd = 1354580, XrefRangeStart = 1354557, XrefRangeEnd = 1354575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureInfo(string name, bool useUserOverride, bool read_only)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useUserOverride;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref read_only;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr__ctor_Private_Void_String_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060051EB RID: 20971 RVA: 0x001BB360 File Offset: 0x001B9560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1354580, XrefRangeEnd = 1354581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CultureInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060051EC RID: 20972 RVA: 0x001BB3AC File Offset: 0x001B95AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1354616, RefRangeEnd = 1354618, XrefRangeStart = 1354581, XrefRangeEnd = 1354616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void insert_into_shared_tables(CultureInfo c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_insert_into_shared_tables_Private_Static_Void_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060051ED RID: 20973 RVA: 0x001BB3F8 File Offset: 0x001B95F8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1354642, RefRangeEnd = 1354646, XrefRangeStart = 1354618, XrefRangeEnd = 1354642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureInfo GetCultureInfo(int culture)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref culture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_GetCultureInfo_Public_Static_CultureInfo_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060051EE RID: 20974 RVA: 0x001BB454 File Offset: 0x001B9654
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1354670, RefRangeEnd = 1354682, XrefRangeStart = 1354646, XrefRangeEnd = 1354670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureInfo GetCultureInfo(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_GetCultureInfo_Public_Static_CultureInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060051EF RID: 20975 RVA: 0x001BB4B4 File Offset: 0x001B96B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1354686, RefRangeEnd = 1354687, XrefRangeStart = 1354682, XrefRangeEnd = 1354686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureInfo CreateCulture(string name, bool reference)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reference;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_CreateCulture_Internal_Static_CultureInfo_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
		}

		// Token: 0x060051F0 RID: 20976 RVA: 0x001BB528 File Offset: 0x001B9728
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1354703, RefRangeEnd = 1354704, XrefRangeStart = 1354687, XrefRangeEnd = 1354703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureInfo CreateSpecificCulture(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_CreateSpecificCulture_Public_Static_CultureInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060051F1 RID: 20977 RVA: 0x001BB588 File Offset: 0x001B9788
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1354708, RefRangeEnd = 1354710, XrefRangeStart = 1354704, XrefRangeEnd = 1354708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ConstructLocaleFromName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_ConstructLocaleFromName_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060051F2 RID: 20978 RVA: 0x001BB5F0 File Offset: 0x001B97F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355276, RefRangeEnd = 1355277, XrefRangeStart = 1354710, XrefRangeEnd = 1355276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureInfo CreateSpecificCultureFromNeutral(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_CreateSpecificCultureFromNeutral_Private_Static_CultureInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x060051F3 RID: 20979 RVA: 0x001BB650 File Offset: 0x001B9850
		public unsafe int CalendarType
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1355277, RefRangeEnd = 1355281, XrefRangeStart = 1355277, XrefRangeEnd = 1355277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_CalendarType_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060051F4 RID: 20980 RVA: 0x001BB6A0 File Offset: 0x001B98A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355302, RefRangeEnd = 1355303, XrefRangeStart = 1355281, XrefRangeEnd = 1355302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Calendar CreateCalendar(int calendarType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref calendarType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_CreateCalendar_Private_Static_Calendar_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr3) : null;
			}
		}

		// Token: 0x060051F5 RID: 20981 RVA: 0x001BB6FC File Offset: 0x001B98FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355303, XrefRangeEnd = 1355314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateNotFoundException(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_CreateNotFoundException_Private_Static_Exception_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x060051F6 RID: 20982 RVA: 0x001BB75C File Offset: 0x001B995C
		public unsafe static CultureInfo DefaultThreadCurrentCulture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355314, XrefRangeEnd = 1355319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_DefaultThreadCurrentCulture_Public_Static_get_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x060051F7 RID: 20983 RVA: 0x001BB7A4 File Offset: 0x001B99A4
		public unsafe static CultureInfo DefaultThreadCurrentUICulture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355319, XrefRangeEnd = 1355324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_DefaultThreadCurrentUICulture_Public_Static_get_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x060051F8 RID: 20984 RVA: 0x001BB7EC File Offset: 0x001B99EC
		public unsafe string SortName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_SortName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x060051F9 RID: 20985 RVA: 0x001BB838 File Offset: 0x001B9A38
		public unsafe static CultureInfo UserDefaultUICulture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355324, XrefRangeEnd = 1355331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_UserDefaultUICulture_Internal_Static_get_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x060051FA RID: 20986 RVA: 0x001BB880 File Offset: 0x001B9A80
		public unsafe static CultureInfo UserDefaultCulture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355331, XrefRangeEnd = 1355335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_get_UserDefaultCulture_Internal_Static_get_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060051FB RID: 20987 RVA: 0x001BB8C8 File Offset: 0x001B9AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355335, XrefRangeEnd = 1355337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeUserPreferredCultureInfoInAppX(CultureInfo.OnCultureInfoChangedDelegate onCultureInfoChangedInAppX)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onCultureInfoChangedInAppX);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_InitializeUserPreferredCultureInfoInAppX_Private_Static_Void_OnCultureInfoChangedDelegate_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060051FC RID: 20988 RVA: 0x001BB914 File Offset: 0x001B9B14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355337, XrefRangeEnd = 1355405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnCultureInfoChangedInAppX(string language)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(language);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_OnCultureInfoChangedInAppX_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060051FD RID: 20989 RVA: 0x001BB960 File Offset: 0x001B9B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1355405, XrefRangeEnd = 1355427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureInfo GetCultureInfoForUserPreferredLanguageInAppX()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.NativeMethodInfoPtr_GetCultureInfoForUserPreferredLanguageInAppX_Internal_Static_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
		}

		// Token: 0x060051FE RID: 20990 RVA: 0x001BB9A8 File Offset: 0x001B9BA8
		// Note: this type is marked as 'beforefieldinit'.
		static CultureInfo()
		{
			Il2CppClassPointerStore<CultureInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "CultureInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr);
			CultureInfo.NativeFieldInfoPtr_invariant_culture_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "invariant_culture_info");
			CultureInfo.NativeFieldInfoPtr_shared_table_lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "shared_table_lock");
			CultureInfo.NativeFieldInfoPtr_default_current_culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "default_current_culture");
			CultureInfo.NativeFieldInfoPtr_m_isReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "m_isReadOnly");
			CultureInfo.NativeFieldInfoPtr_cultureID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "cultureID");
			CultureInfo.NativeFieldInfoPtr_parent_lcid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "parent_lcid");
			CultureInfo.NativeFieldInfoPtr_datetime_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "datetime_index");
			CultureInfo.NativeFieldInfoPtr_number_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "number_index");
			CultureInfo.NativeFieldInfoPtr_default_calendar_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "default_calendar_type");
			CultureInfo.NativeFieldInfoPtr_m_useUserOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "m_useUserOverride");
			CultureInfo.NativeFieldInfoPtr_numInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "numInfo");
			CultureInfo.NativeFieldInfoPtr_dateTimeInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "dateTimeInfo");
			CultureInfo.NativeFieldInfoPtr_textInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "textInfo");
			CultureInfo.NativeFieldInfoPtr_m_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "m_name");
			CultureInfo.NativeFieldInfoPtr_englishname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "englishname");
			CultureInfo.NativeFieldInfoPtr_nativename = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "nativename");
			CultureInfo.NativeFieldInfoPtr_iso3lang = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "iso3lang");
			CultureInfo.NativeFieldInfoPtr_iso2lang = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "iso2lang");
			CultureInfo.NativeFieldInfoPtr_win3lang = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "win3lang");
			CultureInfo.NativeFieldInfoPtr_territory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "territory");
			CultureInfo.NativeFieldInfoPtr_native_calendar_names = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "native_calendar_names");
			CultureInfo.NativeFieldInfoPtr_compareInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "compareInfo");
			CultureInfo.NativeFieldInfoPtr_textinfo_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "textinfo_data");
			CultureInfo.NativeFieldInfoPtr_m_dataItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "m_dataItem");
			CultureInfo.NativeFieldInfoPtr_calendar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "calendar");
			CultureInfo.NativeFieldInfoPtr_parent_culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "parent_culture");
			CultureInfo.NativeFieldInfoPtr_constructed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "constructed");
			CultureInfo.NativeFieldInfoPtr_cached_serialized_form = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "cached_serialized_form");
			CultureInfo.NativeFieldInfoPtr_m_cultureData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "m_cultureData");
			CultureInfo.NativeFieldInfoPtr_m_isInherited = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "m_isInherited");
			CultureInfo.NativeFieldInfoPtr_InvariantCultureId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "InvariantCultureId");
			CultureInfo.NativeFieldInfoPtr_CalendarTypeBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "CalendarTypeBits");
			CultureInfo.NativeFieldInfoPtr_LOCALE_INVARIANT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "LOCALE_INVARIANT");
			CultureInfo.NativeFieldInfoPtr_MSG_READONLY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "MSG_READONLY");
			CultureInfo.NativeFieldInfoPtr_s_DefaultThreadCurrentUICulture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "s_DefaultThreadCurrentUICulture");
			CultureInfo.NativeFieldInfoPtr_s_DefaultThreadCurrentCulture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "s_DefaultThreadCurrentCulture");
			CultureInfo.NativeFieldInfoPtr_shared_by_number = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "shared_by_number");
			CultureInfo.NativeFieldInfoPtr_shared_by_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "shared_by_name");
			CultureInfo.NativeFieldInfoPtr_s_UserPreferredCultureInfoInAppX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "s_UserPreferredCultureInfoInAppX");
			CultureInfo.NativeFieldInfoPtr_IsTaiwanSku = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "IsTaiwanSku");
			CultureInfo.NativeMethodInfoPtr_get__cultureData_Internal_get_CultureData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674194);
			CultureInfo.NativeMethodInfoPtr_get__isInherited_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674195);
			CultureInfo.NativeMethodInfoPtr_get_InvariantCulture_Public_Static_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674196);
			CultureInfo.NativeMethodInfoPtr_get_CurrentCulture_Public_Static_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674197);
			CultureInfo.NativeMethodInfoPtr_get_CurrentUICulture_Public_Static_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674198);
			CultureInfo.NativeMethodInfoPtr_ConstructCurrentCulture_Internal_Static_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674199);
			CultureInfo.NativeMethodInfoPtr_ConstructCurrentUICulture_Internal_Static_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674200);
			CultureInfo.NativeMethodInfoPtr_get_Territory_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674201);
			CultureInfo.NativeMethodInfoPtr_get__name_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674202);
			CultureInfo.NativeMethodInfoPtr_get_LCID_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674203);
			CultureInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674204);
			CultureInfo.NativeMethodInfoPtr_get_Calendar_Public_Virtual_New_get_Calendar_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674205);
			CultureInfo.NativeMethodInfoPtr_get_Parent_Public_Virtual_New_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674206);
			CultureInfo.NativeMethodInfoPtr_get_TextInfo_Public_Virtual_New_get_TextInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674207);
			CultureInfo.NativeMethodInfoPtr_get_TwoLetterISOLanguageName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674208);
			CultureInfo.NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674209);
			CultureInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674210);
			CultureInfo.NativeMethodInfoPtr_GetCultures_Public_Static_Il2CppReferenceArray_1_CultureInfo_CultureTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674211);
			CultureInfo.NativeMethodInfoPtr_GetTextInfoData_Private_Data_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674212);
			CultureInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674213);
			CultureInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674214);
			CultureInfo.NativeMethodInfoPtr_get_CompareInfo_Public_Virtual_New_get_CompareInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674215);
			CultureInfo.NativeMethodInfoPtr_get_IsNeutralCulture_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674216);
			CultureInfo.NativeMethodInfoPtr_CheckNeutral_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674217);
			CultureInfo.NativeMethodInfoPtr_get_NumberFormat_Public_Virtual_New_get_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674218);
			CultureInfo.NativeMethodInfoPtr_set_NumberFormat_Public_Virtual_New_set_Void_NumberFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674219);
			CultureInfo.NativeMethodInfoPtr_get_DateTimeFormat_Public_Virtual_New_get_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674220);
			CultureInfo.NativeMethodInfoPtr_set_DateTimeFormat_Public_Virtual_New_set_Void_DateTimeFormatInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674221);
			CultureInfo.NativeMethodInfoPtr_get_EnglishName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674222);
			CultureInfo.NativeMethodInfoPtr_GetFormat_Public_Virtual_New_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674223);
			CultureInfo.NativeMethodInfoPtr_Construct_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674224);
			CultureInfo.NativeMethodInfoPtr_construct_internal_locale_from_lcid_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674225);
			CultureInfo.NativeMethodInfoPtr_construct_internal_locale_from_name_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674226);
			CultureInfo.NativeMethodInfoPtr_get_current_locale_name_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674227);
			CultureInfo.NativeMethodInfoPtr_internal_get_cultures_Private_Static_Il2CppReferenceArray_1_CultureInfo_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674228);
			CultureInfo.NativeMethodInfoPtr_ConstructInvariant_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674229);
			CultureInfo.NativeMethodInfoPtr_CreateTextInfo_Private_TextInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674230);
			CultureInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674231);
			CultureInfo.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674232);
			CultureInfo.NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674233);
			CultureInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674234);
			CultureInfo.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674235);
			CultureInfo.NativeMethodInfoPtr__ctor_Private_Void_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674236);
			CultureInfo.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674237);
			CultureInfo.NativeMethodInfoPtr_insert_into_shared_tables_Private_Static_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674238);
			CultureInfo.NativeMethodInfoPtr_GetCultureInfo_Public_Static_CultureInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674239);
			CultureInfo.NativeMethodInfoPtr_GetCultureInfo_Public_Static_CultureInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674240);
			CultureInfo.NativeMethodInfoPtr_CreateCulture_Internal_Static_CultureInfo_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674241);
			CultureInfo.NativeMethodInfoPtr_CreateSpecificCulture_Public_Static_CultureInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674242);
			CultureInfo.NativeMethodInfoPtr_ConstructLocaleFromName_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674243);
			CultureInfo.NativeMethodInfoPtr_CreateSpecificCultureFromNeutral_Private_Static_CultureInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674244);
			CultureInfo.NativeMethodInfoPtr_get_CalendarType_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674245);
			CultureInfo.NativeMethodInfoPtr_CreateCalendar_Private_Static_Calendar_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674246);
			CultureInfo.NativeMethodInfoPtr_CreateNotFoundException_Private_Static_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674247);
			CultureInfo.NativeMethodInfoPtr_get_DefaultThreadCurrentCulture_Public_Static_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674248);
			CultureInfo.NativeMethodInfoPtr_get_DefaultThreadCurrentUICulture_Public_Static_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674249);
			CultureInfo.NativeMethodInfoPtr_get_SortName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674250);
			CultureInfo.NativeMethodInfoPtr_get_UserDefaultUICulture_Internal_Static_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674251);
			CultureInfo.NativeMethodInfoPtr_get_UserDefaultCulture_Internal_Static_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674252);
			CultureInfo.NativeMethodInfoPtr_InitializeUserPreferredCultureInfoInAppX_Private_Static_Void_OnCultureInfoChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674253);
			CultureInfo.NativeMethodInfoPtr_OnCultureInfoChangedInAppX_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674254);
			CultureInfo.NativeMethodInfoPtr_GetCultureInfoForUserPreferredLanguageInAppX_Internal_Static_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, 100674255);
		}

		// Token: 0x060051FF RID: 20991 RVA: 0x0000215C File Offset: 0x0000035C
		public CultureInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x06005200 RID: 20992 RVA: 0x001BC1D0 File Offset: 0x001BA3D0
		// (set) Token: 0x06005201 RID: 20993 RVA: 0x001BC1FB File Offset: 0x001BA3FB
		public unsafe static CultureInfo invariant_culture_info
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_invariant_culture_info, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_invariant_culture_info, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x06005202 RID: 20994 RVA: 0x001BC210 File Offset: 0x001BA410
		// (set) Token: 0x06005203 RID: 20995 RVA: 0x001BC23B File Offset: 0x001BA43B
		public unsafe static Object shared_table_lock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_shared_table_lock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_shared_table_lock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x06005204 RID: 20996 RVA: 0x001BC250 File Offset: 0x001BA450
		// (set) Token: 0x06005205 RID: 20997 RVA: 0x001BC27B File Offset: 0x001BA47B
		public unsafe static CultureInfo default_current_culture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_default_current_culture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_default_current_culture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x06005206 RID: 20998 RVA: 0x001BC290 File Offset: 0x001BA490
		// (set) Token: 0x06005207 RID: 20999 RVA: 0x001BC2B8 File Offset: 0x001BA4B8
		public unsafe bool m_isReadOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_isReadOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_isReadOnly)) = value;
			}
		}

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x06005208 RID: 21000 RVA: 0x001BC2DC File Offset: 0x001BA4DC
		// (set) Token: 0x06005209 RID: 21001 RVA: 0x001BC304 File Offset: 0x001BA504
		public unsafe int cultureID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_cultureID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_cultureID)) = value;
			}
		}

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x0600520A RID: 21002 RVA: 0x001BC328 File Offset: 0x001BA528
		// (set) Token: 0x0600520B RID: 21003 RVA: 0x001BC350 File Offset: 0x001BA550
		public unsafe int parent_lcid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_parent_lcid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_parent_lcid)) = value;
			}
		}

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x0600520C RID: 21004 RVA: 0x001BC374 File Offset: 0x001BA574
		// (set) Token: 0x0600520D RID: 21005 RVA: 0x001BC39C File Offset: 0x001BA59C
		public unsafe int datetime_index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_datetime_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_datetime_index)) = value;
			}
		}

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x0600520E RID: 21006 RVA: 0x001BC3C0 File Offset: 0x001BA5C0
		// (set) Token: 0x0600520F RID: 21007 RVA: 0x001BC3E8 File Offset: 0x001BA5E8
		public unsafe int number_index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_number_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_number_index)) = value;
			}
		}

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x06005210 RID: 21008 RVA: 0x001BC40C File Offset: 0x001BA60C
		// (set) Token: 0x06005211 RID: 21009 RVA: 0x001BC434 File Offset: 0x001BA634
		public unsafe int default_calendar_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_default_calendar_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_default_calendar_type)) = value;
			}
		}

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x06005212 RID: 21010 RVA: 0x001BC458 File Offset: 0x001BA658
		// (set) Token: 0x06005213 RID: 21011 RVA: 0x001BC480 File Offset: 0x001BA680
		public unsafe bool m_useUserOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_useUserOverride);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_useUserOverride)) = value;
			}
		}

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x06005214 RID: 21012 RVA: 0x001BC4A4 File Offset: 0x001BA6A4
		// (set) Token: 0x06005215 RID: 21013 RVA: 0x001BC4D8 File Offset: 0x001BA6D8
		public unsafe NumberFormatInfo numInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_numInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NumberFormatInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_numInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x06005216 RID: 21014 RVA: 0x001BC500 File Offset: 0x001BA700
		// (set) Token: 0x06005217 RID: 21015 RVA: 0x001BC534 File Offset: 0x001BA734
		public unsafe DateTimeFormatInfo dateTimeInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_dateTimeInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DateTimeFormatInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_dateTimeInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06005218 RID: 21016 RVA: 0x001BC55C File Offset: 0x001BA75C
		// (set) Token: 0x06005219 RID: 21017 RVA: 0x001BC590 File Offset: 0x001BA790
		public unsafe TextInfo textInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_textInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_textInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x0600521A RID: 21018 RVA: 0x001BC5B8 File Offset: 0x001BA7B8
		// (set) Token: 0x0600521B RID: 21019 RVA: 0x001BC5E1 File Offset: 0x001BA7E1
		public unsafe string m_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x0600521C RID: 21020 RVA: 0x001BC608 File Offset: 0x001BA808
		// (set) Token: 0x0600521D RID: 21021 RVA: 0x001BC631 File Offset: 0x001BA831
		public unsafe string englishname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_englishname);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_englishname), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x0600521E RID: 21022 RVA: 0x001BC658 File Offset: 0x001BA858
		// (set) Token: 0x0600521F RID: 21023 RVA: 0x001BC681 File Offset: 0x001BA881
		public unsafe string nativename
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_nativename);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_nativename), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x06005220 RID: 21024 RVA: 0x001BC6A8 File Offset: 0x001BA8A8
		// (set) Token: 0x06005221 RID: 21025 RVA: 0x001BC6D1 File Offset: 0x001BA8D1
		public unsafe string iso3lang
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_iso3lang);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_iso3lang), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x06005222 RID: 21026 RVA: 0x001BC6F8 File Offset: 0x001BA8F8
		// (set) Token: 0x06005223 RID: 21027 RVA: 0x001BC721 File Offset: 0x001BA921
		public unsafe string iso2lang
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_iso2lang);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_iso2lang), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x06005224 RID: 21028 RVA: 0x001BC748 File Offset: 0x001BA948
		// (set) Token: 0x06005225 RID: 21029 RVA: 0x001BC771 File Offset: 0x001BA971
		public unsafe string win3lang
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_win3lang);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_win3lang), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x06005226 RID: 21030 RVA: 0x001BC798 File Offset: 0x001BA998
		// (set) Token: 0x06005227 RID: 21031 RVA: 0x001BC7C1 File Offset: 0x001BA9C1
		public unsafe string territory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_territory);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_territory), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06005228 RID: 21032 RVA: 0x001BC7E8 File Offset: 0x001BA9E8
		// (set) Token: 0x06005229 RID: 21033 RVA: 0x001BC81C File Offset: 0x001BAA1C
		public unsafe Il2CppStringArray native_calendar_names
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_native_calendar_names);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_native_calendar_names), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x0600522A RID: 21034 RVA: 0x001BC844 File Offset: 0x001BAA44
		// (set) Token: 0x0600522B RID: 21035 RVA: 0x001BC878 File Offset: 0x001BAA78
		public unsafe CompareInfo compareInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_compareInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_compareInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x0600522C RID: 21036 RVA: 0x001BC8A0 File Offset: 0x001BAAA0
		// (set) Token: 0x0600522D RID: 21037 RVA: 0x001BC8D4 File Offset: 0x001BAAD4
		public unsafe void* textinfo_data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_textinfo_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<void*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_textinfo_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x0600522E RID: 21038 RVA: 0x001BC8FC File Offset: 0x001BAAFC
		// (set) Token: 0x0600522F RID: 21039 RVA: 0x001BC924 File Offset: 0x001BAB24
		public unsafe int m_dataItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_dataItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_dataItem)) = value;
			}
		}

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06005230 RID: 21040 RVA: 0x001BC948 File Offset: 0x001BAB48
		// (set) Token: 0x06005231 RID: 21041 RVA: 0x001BC97C File Offset: 0x001BAB7C
		public unsafe Calendar calendar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_calendar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Calendar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_calendar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06005232 RID: 21042 RVA: 0x001BC9A4 File Offset: 0x001BABA4
		// (set) Token: 0x06005233 RID: 21043 RVA: 0x001BC9D8 File Offset: 0x001BABD8
		public unsafe CultureInfo parent_culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_parent_culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_parent_culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06005234 RID: 21044 RVA: 0x001BCA00 File Offset: 0x001BAC00
		// (set) Token: 0x06005235 RID: 21045 RVA: 0x001BCA28 File Offset: 0x001BAC28
		public unsafe bool constructed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_constructed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_constructed)) = value;
			}
		}

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x06005236 RID: 21046 RVA: 0x001BCA4C File Offset: 0x001BAC4C
		// (set) Token: 0x06005237 RID: 21047 RVA: 0x001BCA80 File Offset: 0x001BAC80
		public unsafe Il2CppStructArray<byte> cached_serialized_form
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_cached_serialized_form);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_cached_serialized_form), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x06005238 RID: 21048 RVA: 0x001BCAA8 File Offset: 0x001BACA8
		// (set) Token: 0x06005239 RID: 21049 RVA: 0x001BCADC File Offset: 0x001BACDC
		public unsafe CultureData m_cultureData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_cultureData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_cultureData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x0600523A RID: 21050 RVA: 0x001BCB04 File Offset: 0x001BAD04
		// (set) Token: 0x0600523B RID: 21051 RVA: 0x001BCB2C File Offset: 0x001BAD2C
		public unsafe bool m_isInherited
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_isInherited);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CultureInfo.NativeFieldInfoPtr_m_isInherited)) = value;
			}
		}

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x0600523C RID: 21052 RVA: 0x001BCB50 File Offset: 0x001BAD50
		// (set) Token: 0x0600523D RID: 21053 RVA: 0x001BCB6E File Offset: 0x001BAD6E
		public unsafe static int InvariantCultureId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_InvariantCultureId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_InvariantCultureId, (void*)(&value));
			}
		}

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x0600523E RID: 21054 RVA: 0x001BCB80 File Offset: 0x001BAD80
		// (set) Token: 0x0600523F RID: 21055 RVA: 0x001BCB9E File Offset: 0x001BAD9E
		public unsafe static int CalendarTypeBits
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_CalendarTypeBits, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_CalendarTypeBits, (void*)(&value));
			}
		}

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x06005240 RID: 21056 RVA: 0x001BCBB0 File Offset: 0x001BADB0
		// (set) Token: 0x06005241 RID: 21057 RVA: 0x001BCBCE File Offset: 0x001BADCE
		public unsafe static int LOCALE_INVARIANT
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_LOCALE_INVARIANT, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_LOCALE_INVARIANT, (void*)(&value));
			}
		}

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x06005242 RID: 21058 RVA: 0x001BCBE0 File Offset: 0x001BADE0
		// (set) Token: 0x06005243 RID: 21059 RVA: 0x001BCC00 File Offset: 0x001BAE00
		public unsafe static string MSG_READONLY
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_MSG_READONLY, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_MSG_READONLY, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x06005244 RID: 21060 RVA: 0x001BCC18 File Offset: 0x001BAE18
		// (set) Token: 0x06005245 RID: 21061 RVA: 0x001BCC43 File Offset: 0x001BAE43
		public unsafe static CultureInfo s_DefaultThreadCurrentUICulture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_s_DefaultThreadCurrentUICulture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_s_DefaultThreadCurrentUICulture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x06005246 RID: 21062 RVA: 0x001BCC58 File Offset: 0x001BAE58
		// (set) Token: 0x06005247 RID: 21063 RVA: 0x001BCC83 File Offset: 0x001BAE83
		public unsafe static CultureInfo s_DefaultThreadCurrentCulture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_s_DefaultThreadCurrentCulture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_s_DefaultThreadCurrentCulture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x06005248 RID: 21064 RVA: 0x001BCC98 File Offset: 0x001BAE98
		// (set) Token: 0x06005249 RID: 21065 RVA: 0x001BCCC3 File Offset: 0x001BAEC3
		public unsafe static Dictionary<int, CultureInfo> shared_by_number
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_shared_by_number, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, CultureInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_shared_by_number, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x0600524A RID: 21066 RVA: 0x001BCCD8 File Offset: 0x001BAED8
		// (set) Token: 0x0600524B RID: 21067 RVA: 0x001BCD03 File Offset: 0x001BAF03
		public unsafe static Dictionary<string, CultureInfo> shared_by_name
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_shared_by_name, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, CultureInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_shared_by_name, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x0600524C RID: 21068 RVA: 0x001BCD18 File Offset: 0x001BAF18
		// (set) Token: 0x0600524D RID: 21069 RVA: 0x001BCD43 File Offset: 0x001BAF43
		public unsafe static CultureInfo s_UserPreferredCultureInfoInAppX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_s_UserPreferredCultureInfoInAppX, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_s_UserPreferredCultureInfoInAppX, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x0600524E RID: 21070 RVA: 0x001BCD58 File Offset: 0x001BAF58
		// (set) Token: 0x0600524F RID: 21071 RVA: 0x001BCD76 File Offset: 0x001BAF76
		public unsafe static bool IsTaiwanSku
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CultureInfo.NativeFieldInfoPtr_IsTaiwanSku, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CultureInfo.NativeFieldInfoPtr_IsTaiwanSku, (void*)(&value));
			}
		}

		// Token: 0x04004547 RID: 17735
		private static readonly IntPtr NativeFieldInfoPtr_invariant_culture_info;

		// Token: 0x04004548 RID: 17736
		private static readonly IntPtr NativeFieldInfoPtr_shared_table_lock;

		// Token: 0x04004549 RID: 17737
		private static readonly IntPtr NativeFieldInfoPtr_default_current_culture;

		// Token: 0x0400454A RID: 17738
		private static readonly IntPtr NativeFieldInfoPtr_m_isReadOnly;

		// Token: 0x0400454B RID: 17739
		private static readonly IntPtr NativeFieldInfoPtr_cultureID;

		// Token: 0x0400454C RID: 17740
		private static readonly IntPtr NativeFieldInfoPtr_parent_lcid;

		// Token: 0x0400454D RID: 17741
		private static readonly IntPtr NativeFieldInfoPtr_datetime_index;

		// Token: 0x0400454E RID: 17742
		private static readonly IntPtr NativeFieldInfoPtr_number_index;

		// Token: 0x0400454F RID: 17743
		private static readonly IntPtr NativeFieldInfoPtr_default_calendar_type;

		// Token: 0x04004550 RID: 17744
		private static readonly IntPtr NativeFieldInfoPtr_m_useUserOverride;

		// Token: 0x04004551 RID: 17745
		private static readonly IntPtr NativeFieldInfoPtr_numInfo;

		// Token: 0x04004552 RID: 17746
		private static readonly IntPtr NativeFieldInfoPtr_dateTimeInfo;

		// Token: 0x04004553 RID: 17747
		private static readonly IntPtr NativeFieldInfoPtr_textInfo;

		// Token: 0x04004554 RID: 17748
		private static readonly IntPtr NativeFieldInfoPtr_m_name;

		// Token: 0x04004555 RID: 17749
		private static readonly IntPtr NativeFieldInfoPtr_englishname;

		// Token: 0x04004556 RID: 17750
		private static readonly IntPtr NativeFieldInfoPtr_nativename;

		// Token: 0x04004557 RID: 17751
		private static readonly IntPtr NativeFieldInfoPtr_iso3lang;

		// Token: 0x04004558 RID: 17752
		private static readonly IntPtr NativeFieldInfoPtr_iso2lang;

		// Token: 0x04004559 RID: 17753
		private static readonly IntPtr NativeFieldInfoPtr_win3lang;

		// Token: 0x0400455A RID: 17754
		private static readonly IntPtr NativeFieldInfoPtr_territory;

		// Token: 0x0400455B RID: 17755
		private static readonly IntPtr NativeFieldInfoPtr_native_calendar_names;

		// Token: 0x0400455C RID: 17756
		private static readonly IntPtr NativeFieldInfoPtr_compareInfo;

		// Token: 0x0400455D RID: 17757
		private static readonly IntPtr NativeFieldInfoPtr_textinfo_data;

		// Token: 0x0400455E RID: 17758
		private static readonly IntPtr NativeFieldInfoPtr_m_dataItem;

		// Token: 0x0400455F RID: 17759
		private static readonly IntPtr NativeFieldInfoPtr_calendar;

		// Token: 0x04004560 RID: 17760
		private static readonly IntPtr NativeFieldInfoPtr_parent_culture;

		// Token: 0x04004561 RID: 17761
		private static readonly IntPtr NativeFieldInfoPtr_constructed;

		// Token: 0x04004562 RID: 17762
		private static readonly IntPtr NativeFieldInfoPtr_cached_serialized_form;

		// Token: 0x04004563 RID: 17763
		private static readonly IntPtr NativeFieldInfoPtr_m_cultureData;

		// Token: 0x04004564 RID: 17764
		private static readonly IntPtr NativeFieldInfoPtr_m_isInherited;

		// Token: 0x04004565 RID: 17765
		private static readonly IntPtr NativeFieldInfoPtr_InvariantCultureId;

		// Token: 0x04004566 RID: 17766
		private static readonly IntPtr NativeFieldInfoPtr_CalendarTypeBits;

		// Token: 0x04004567 RID: 17767
		private static readonly IntPtr NativeFieldInfoPtr_LOCALE_INVARIANT;

		// Token: 0x04004568 RID: 17768
		private static readonly IntPtr NativeFieldInfoPtr_MSG_READONLY;

		// Token: 0x04004569 RID: 17769
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultThreadCurrentUICulture;

		// Token: 0x0400456A RID: 17770
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultThreadCurrentCulture;

		// Token: 0x0400456B RID: 17771
		private static readonly IntPtr NativeFieldInfoPtr_shared_by_number;

		// Token: 0x0400456C RID: 17772
		private static readonly IntPtr NativeFieldInfoPtr_shared_by_name;

		// Token: 0x0400456D RID: 17773
		private static readonly IntPtr NativeFieldInfoPtr_s_UserPreferredCultureInfoInAppX;

		// Token: 0x0400456E RID: 17774
		private static readonly IntPtr NativeFieldInfoPtr_IsTaiwanSku;

		// Token: 0x0400456F RID: 17775
		private static readonly IntPtr NativeMethodInfoPtr_get__cultureData_Internal_get_CultureData_0;

		// Token: 0x04004570 RID: 17776
		private static readonly IntPtr NativeMethodInfoPtr_get__isInherited_Internal_get_Boolean_0;

		// Token: 0x04004571 RID: 17777
		private static readonly IntPtr NativeMethodInfoPtr_get_InvariantCulture_Public_Static_get_CultureInfo_0;

		// Token: 0x04004572 RID: 17778
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentCulture_Public_Static_get_CultureInfo_0;

		// Token: 0x04004573 RID: 17779
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUICulture_Public_Static_get_CultureInfo_0;

		// Token: 0x04004574 RID: 17780
		private static readonly IntPtr NativeMethodInfoPtr_ConstructCurrentCulture_Internal_Static_CultureInfo_0;

		// Token: 0x04004575 RID: 17781
		private static readonly IntPtr NativeMethodInfoPtr_ConstructCurrentUICulture_Internal_Static_CultureInfo_0;

		// Token: 0x04004576 RID: 17782
		private static readonly IntPtr NativeMethodInfoPtr_get_Territory_Internal_get_String_0;

		// Token: 0x04004577 RID: 17783
		private static readonly IntPtr NativeMethodInfoPtr_get__name_Internal_get_String_0;

		// Token: 0x04004578 RID: 17784
		private static readonly IntPtr NativeMethodInfoPtr_get_LCID_Public_Virtual_New_get_Int32_0;

		// Token: 0x04004579 RID: 17785
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0;

		// Token: 0x0400457A RID: 17786
		private static readonly IntPtr NativeMethodInfoPtr_get_Calendar_Public_Virtual_New_get_Calendar_0;

		// Token: 0x0400457B RID: 17787
		private static readonly IntPtr NativeMethodInfoPtr_get_Parent_Public_Virtual_New_get_CultureInfo_0;

		// Token: 0x0400457C RID: 17788
		private static readonly IntPtr NativeMethodInfoPtr_get_TextInfo_Public_Virtual_New_get_TextInfo_0;

		// Token: 0x0400457D RID: 17789
		private static readonly IntPtr NativeMethodInfoPtr_get_TwoLetterISOLanguageName_Public_Virtual_New_get_String_0;

		// Token: 0x0400457E RID: 17790
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Public_Virtual_New_Object_0;

		// Token: 0x0400457F RID: 17791
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04004580 RID: 17792
		private static readonly IntPtr NativeMethodInfoPtr_GetCultures_Public_Static_Il2CppReferenceArray_1_CultureInfo_CultureTypes_0;

		// Token: 0x04004581 RID: 17793
		private static readonly IntPtr NativeMethodInfoPtr_GetTextInfoData_Private_Data_0;

		// Token: 0x04004582 RID: 17794
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04004583 RID: 17795
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04004584 RID: 17796
		private static readonly IntPtr NativeMethodInfoPtr_get_CompareInfo_Public_Virtual_New_get_CompareInfo_0;

		// Token: 0x04004585 RID: 17797
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNeutralCulture_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04004586 RID: 17798
		private static readonly IntPtr NativeMethodInfoPtr_CheckNeutral_Private_Void_0;

		// Token: 0x04004587 RID: 17799
		private static readonly IntPtr NativeMethodInfoPtr_get_NumberFormat_Public_Virtual_New_get_NumberFormatInfo_0;

		// Token: 0x04004588 RID: 17800
		private static readonly IntPtr NativeMethodInfoPtr_set_NumberFormat_Public_Virtual_New_set_Void_NumberFormatInfo_0;

		// Token: 0x04004589 RID: 17801
		private static readonly IntPtr NativeMethodInfoPtr_get_DateTimeFormat_Public_Virtual_New_get_DateTimeFormatInfo_0;

		// Token: 0x0400458A RID: 17802
		private static readonly IntPtr NativeMethodInfoPtr_set_DateTimeFormat_Public_Virtual_New_set_Void_DateTimeFormatInfo_0;

		// Token: 0x0400458B RID: 17803
		private static readonly IntPtr NativeMethodInfoPtr_get_EnglishName_Public_Virtual_New_get_String_0;

		// Token: 0x0400458C RID: 17804
		private static readonly IntPtr NativeMethodInfoPtr_GetFormat_Public_Virtual_New_Object_Type_0;

		// Token: 0x0400458D RID: 17805
		private static readonly IntPtr NativeMethodInfoPtr_Construct_Private_Void_0;

		// Token: 0x0400458E RID: 17806
		private static readonly IntPtr NativeMethodInfoPtr_construct_internal_locale_from_lcid_Private_Boolean_Int32_0;

		// Token: 0x0400458F RID: 17807
		private static readonly IntPtr NativeMethodInfoPtr_construct_internal_locale_from_name_Private_Boolean_String_0;

		// Token: 0x04004590 RID: 17808
		private static readonly IntPtr NativeMethodInfoPtr_get_current_locale_name_Private_Static_String_0;

		// Token: 0x04004591 RID: 17809
		private static readonly IntPtr NativeMethodInfoPtr_internal_get_cultures_Private_Static_Il2CppReferenceArray_1_CultureInfo_Boolean_Boolean_Boolean_0;

		// Token: 0x04004592 RID: 17810
		private static readonly IntPtr NativeMethodInfoPtr_ConstructInvariant_Private_Void_Boolean_0;

		// Token: 0x04004593 RID: 17811
		private static readonly IntPtr NativeMethodInfoPtr_CreateTextInfo_Private_TextInfo_Boolean_0;

		// Token: 0x04004594 RID: 17812
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04004595 RID: 17813
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0;

		// Token: 0x04004596 RID: 17814
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Int32_Boolean_Boolean_0;

		// Token: 0x04004597 RID: 17815
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004598 RID: 17816
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_0;

		// Token: 0x04004599 RID: 17817
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_Boolean_Boolean_0;

		// Token: 0x0400459A RID: 17818
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400459B RID: 17819
		private static readonly IntPtr NativeMethodInfoPtr_insert_into_shared_tables_Private_Static_Void_CultureInfo_0;

		// Token: 0x0400459C RID: 17820
		private static readonly IntPtr NativeMethodInfoPtr_GetCultureInfo_Public_Static_CultureInfo_Int32_0;

		// Token: 0x0400459D RID: 17821
		private static readonly IntPtr NativeMethodInfoPtr_GetCultureInfo_Public_Static_CultureInfo_String_0;

		// Token: 0x0400459E RID: 17822
		private static readonly IntPtr NativeMethodInfoPtr_CreateCulture_Internal_Static_CultureInfo_String_Boolean_0;

		// Token: 0x0400459F RID: 17823
		private static readonly IntPtr NativeMethodInfoPtr_CreateSpecificCulture_Public_Static_CultureInfo_String_0;

		// Token: 0x040045A0 RID: 17824
		private static readonly IntPtr NativeMethodInfoPtr_ConstructLocaleFromName_Private_Boolean_String_0;

		// Token: 0x040045A1 RID: 17825
		private static readonly IntPtr NativeMethodInfoPtr_CreateSpecificCultureFromNeutral_Private_Static_CultureInfo_String_0;

		// Token: 0x040045A2 RID: 17826
		private static readonly IntPtr NativeMethodInfoPtr_get_CalendarType_Internal_get_Int32_0;

		// Token: 0x040045A3 RID: 17827
		private static readonly IntPtr NativeMethodInfoPtr_CreateCalendar_Private_Static_Calendar_Int32_0;

		// Token: 0x040045A4 RID: 17828
		private static readonly IntPtr NativeMethodInfoPtr_CreateNotFoundException_Private_Static_Exception_String_0;

		// Token: 0x040045A5 RID: 17829
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultThreadCurrentCulture_Public_Static_get_CultureInfo_0;

		// Token: 0x040045A6 RID: 17830
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultThreadCurrentUICulture_Public_Static_get_CultureInfo_0;

		// Token: 0x040045A7 RID: 17831
		private static readonly IntPtr NativeMethodInfoPtr_get_SortName_Internal_get_String_0;

		// Token: 0x040045A8 RID: 17832
		private static readonly IntPtr NativeMethodInfoPtr_get_UserDefaultUICulture_Internal_Static_get_CultureInfo_0;

		// Token: 0x040045A9 RID: 17833
		private static readonly IntPtr NativeMethodInfoPtr_get_UserDefaultCulture_Internal_Static_get_CultureInfo_0;

		// Token: 0x040045AA RID: 17834
		private static readonly IntPtr NativeMethodInfoPtr_InitializeUserPreferredCultureInfoInAppX_Private_Static_Void_OnCultureInfoChangedDelegate_0;

		// Token: 0x040045AB RID: 17835
		private static readonly IntPtr NativeMethodInfoPtr_OnCultureInfoChangedInAppX_Private_Static_Void_String_0;

		// Token: 0x040045AC RID: 17836
		private static readonly IntPtr NativeMethodInfoPtr_GetCultureInfoForUserPreferredLanguageInAppX_Internal_Static_CultureInfo_0;

		// Token: 0x02000698 RID: 1688
		[StructLayout(2)]
		public struct Data
		{
			// Token: 0x06005250 RID: 21072 RVA: 0x001BCD88 File Offset: 0x001BAF88
			// Note: this type is marked as 'beforefieldinit'.
			static Data()
			{
				Il2CppClassPointerStore<CultureInfo.Data>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "Data");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CultureInfo.Data>.NativeClassPtr);
				CultureInfo.Data.NativeFieldInfoPtr_ansi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo.Data>.NativeClassPtr, "ansi");
				CultureInfo.Data.NativeFieldInfoPtr_ebcdic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo.Data>.NativeClassPtr, "ebcdic");
				CultureInfo.Data.NativeFieldInfoPtr_mac = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo.Data>.NativeClassPtr, "mac");
				CultureInfo.Data.NativeFieldInfoPtr_oem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo.Data>.NativeClassPtr, "oem");
				CultureInfo.Data.NativeFieldInfoPtr_right_to_left = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo.Data>.NativeClassPtr, "right_to_left");
				CultureInfo.Data.NativeFieldInfoPtr_list_sep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CultureInfo.Data>.NativeClassPtr, "list_sep");
			}

			// Token: 0x06005251 RID: 21073 RVA: 0x001BCE2B File Offset: 0x001BB02B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CultureInfo.Data>.NativeClassPtr, ref this));
			}

			// Token: 0x040045AD RID: 17837
			private static readonly IntPtr NativeFieldInfoPtr_ansi;

			// Token: 0x040045AE RID: 17838
			private static readonly IntPtr NativeFieldInfoPtr_ebcdic;

			// Token: 0x040045AF RID: 17839
			private static readonly IntPtr NativeFieldInfoPtr_mac;

			// Token: 0x040045B0 RID: 17840
			private static readonly IntPtr NativeFieldInfoPtr_oem;

			// Token: 0x040045B1 RID: 17841
			private static readonly IntPtr NativeFieldInfoPtr_right_to_left;

			// Token: 0x040045B2 RID: 17842
			private static readonly IntPtr NativeFieldInfoPtr_list_sep;

			// Token: 0x040045B3 RID: 17843
			[FieldOffset(0)]
			public int ansi;

			// Token: 0x040045B4 RID: 17844
			[FieldOffset(4)]
			public int ebcdic;

			// Token: 0x040045B5 RID: 17845
			[FieldOffset(8)]
			public int mac;

			// Token: 0x040045B6 RID: 17846
			[FieldOffset(12)]
			public int oem;

			// Token: 0x040045B7 RID: 17847
			[FieldOffset(16)]
			[MarshalAs(4)]
			public bool right_to_left;

			// Token: 0x040045B8 RID: 17848
			[FieldOffset(17)]
			public byte list_sep;
		}

		// Token: 0x02000699 RID: 1689
		public sealed class OnCultureInfoChangedDelegate : MulticastDelegate
		{
			// Token: 0x06005252 RID: 21074 RVA: 0x001BCE40 File Offset: 0x001BB040
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnCultureInfoChangedDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CultureInfo.OnCultureInfoChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.OnCultureInfoChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06005253 RID: 21075 RVA: 0x001BCEB8 File Offset: 0x001BB0B8
			[CallerCount(0)]
			public unsafe void Invoke(string language)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(language);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CultureInfo.OnCultureInfoChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005254 RID: 21076 RVA: 0x001BCF11 File Offset: 0x001BB111
			// Note: this type is marked as 'beforefieldinit'.
			static OnCultureInfoChangedDelegate()
			{
				Il2CppClassPointerStore<CultureInfo.OnCultureInfoChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CultureInfo>.NativeClassPtr, "OnCultureInfoChangedDelegate");
				CultureInfo.OnCultureInfoChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo.OnCultureInfoChangedDelegate>.NativeClassPtr, 100674257);
				CultureInfo.OnCultureInfoChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CultureInfo.OnCultureInfoChangedDelegate>.NativeClassPtr, 100674258);
			}

			// Token: 0x06005255 RID: 21077 RVA: 0x00005EF1 File Offset: 0x000040F1
			public OnCultureInfoChangedDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06005256 RID: 21078 RVA: 0x001BCF4F File Offset: 0x001BB14F
			public static implicit operator CultureInfo.OnCultureInfoChangedDelegate(Action<string> A_0)
			{
				return DelegateSupport.ConvertDelegate<CultureInfo.OnCultureInfoChangedDelegate>(A_0);
			}

			// Token: 0x06005257 RID: 21079 RVA: 0x001BCF57 File Offset: 0x001BB157
			public static CultureInfo.OnCultureInfoChangedDelegate operator +(CultureInfo.OnCultureInfoChangedDelegate A_0, CultureInfo.OnCultureInfoChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<CultureInfo.OnCultureInfoChangedDelegate>();
			}

			// Token: 0x06005258 RID: 21080 RVA: 0x001BCF65 File Offset: 0x001BB165
			public static CultureInfo.OnCultureInfoChangedDelegate operator -(CultureInfo.OnCultureInfoChangedDelegate A_0, CultureInfo.OnCultureInfoChangedDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<CultureInfo.OnCultureInfoChangedDelegate>();
				}
				return delegate2;
			}

			// Token: 0x040045B9 RID: 17849
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040045BA RID: 17850
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0;
		}
	}
}
