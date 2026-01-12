using System;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Dynamic;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Numerics;
using Il2CppSystem.Reflection;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000116 RID: 278
	[DefaultMember("Item")]
	public class JToken : Object
	{
		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x0004EBE0 File Offset: 0x0004CDE0
		// (set) Token: 0x06000DF3 RID: 3571 RVA: 0x0004EC38 File Offset: 0x0004CE38
		public unsafe JContainer Parent
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_get_Parent_Public_get_JContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JContainer>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_set_Parent_Internal_set_Void_JContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x0004EC94 File Offset: 0x0004CE94
		public unsafe JToken Root
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896024, XrefRangeEnd = 896025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_get_Root_Public_get_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
			}
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0004ECEC File Offset: 0x0004CEEC
		[CallerCount(0)]
		public unsafe virtual JToken CloneToken(JsonCloneSettings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JToken.NativeMethodInfoPtr_CloneToken_Internal_Abstract_Virtual_New_JToken_JsonCloneSettings_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x0004ED64 File Offset: 0x0004CF64
		public unsafe virtual JTokenType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JToken.NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_JTokenType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0004EDC0 File Offset: 0x0004CFC0
		public unsafe virtual bool HasValues
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JToken.NativeMethodInfoPtr_get_HasValues_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x0004EE1C File Offset: 0x0004D01C
		// (set) Token: 0x06000DF9 RID: 3577 RVA: 0x0004EE74 File Offset: 0x0004D074
		public unsafe JToken Next
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_get_Next_Public_get_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_set_Next_Internal_set_Void_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0004EED0 File Offset: 0x0004D0D0
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x0004EF28 File Offset: 0x0004D128
		public unsafe JToken Previous
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_get_Previous_Public_get_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_set_Previous_Internal_set_Void_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x0004EF84 File Offset: 0x0004D184
		public unsafe string Path
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 896059, RefRangeEnd = 896060, XrefRangeStart = 896025, XrefRangeEnd = 896059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_get_Path_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0004EFD0 File Offset: 0x0004D1D0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JToken()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JToken>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x0004F01C File Offset: 0x0004D21C
		public unsafe virtual JToken First
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896060, XrefRangeEnd = 896072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JToken.NativeMethodInfoPtr_get_First_Public_Virtual_New_get_JToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x0004F080 File Offset: 0x0004D280
		public unsafe virtual JToken Last
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896072, XrefRangeEnd = 896084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JToken.NativeMethodInfoPtr_get_Last_Public_Virtual_New_get_JToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0004F0E4 File Offset: 0x0004D2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896084, XrefRangeEnd = 896088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual JEnumerable<JToken> Children()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JToken.NativeMethodInfoPtr_Children_Public_Virtual_New_JEnumerable_1_JToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new JEnumerable<JToken>(intPtr);
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0004F13C File Offset: 0x0004D33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896088, XrefRangeEnd = 896095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_Remove_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0004F180 File Offset: 0x0004D380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896095, XrefRangeEnd = 896102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Replace(JToken value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_Replace_Public_Void_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0004F1DC File Offset: 0x0004D3DC
		[CallerCount(0)]
		public unsafe virtual void WriteTo(JsonWriter writer, Il2CppReferenceArray<JsonConverter> converters = null)
		{
			if (converters == null)
			{
				converters = new Il2CppReferenceArray<JsonConverter>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JToken.NativeMethodInfoPtr_WriteTo_Public_Abstract_Virtual_New_Void_JsonWriter_Il2CppReferenceArray_1_JsonConverter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0004F270 File Offset: 0x0004D470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896102, XrefRangeEnd = 896108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JToken.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0004F2C8 File Offset: 0x0004D4C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896127, RefRangeEnd = 896128, XrefRangeStart = 896108, XrefRangeEnd = 896127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(Formatting formatting, Il2CppReferenceArray<JsonConverter> converters = null)
		{
			if (converters == null)
			{
				converters = new Il2CppReferenceArray<JsonConverter>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref formatting;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_ToString_Public_String_Formatting_Il2CppReferenceArray_1_JsonConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0004F354 File Offset: 0x0004D554
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 896131, RefRangeEnd = 896169, XrefRangeStart = 896128, XrefRangeEnd = 896131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JValue EnsureValue(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_EnsureValue_Private_Static_JValue_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JValue>(intPtr3) : null;
			}
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0004F3B4 File Offset: 0x0004D5B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896177, RefRangeEnd = 896178, XrefRangeStart = 896169, XrefRangeEnd = 896177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetType(JToken token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_GetType_Private_Static_String_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0004F408 File Offset: 0x0004D608
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 896181, RefRangeEnd = 896200, XrefRangeStart = 896178, XrefRangeEnd = 896181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ValidateToken(JToken o, Il2CppStructArray<JTokenType> validTypes, bool nullable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(validTypes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nullable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_ValidateToken_Private_Static_Boolean_JToken_Il2CppStructArray_1_JTokenType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0004F48C File Offset: 0x0004D68C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896242, RefRangeEnd = 896243, XrefRangeStart = 896200, XrefRangeEnd = 896242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator bool(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Boolean_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0004F4E4 File Offset: 0x0004D6E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896243, XrefRangeEnd = 896264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator DateTimeOffset(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_DateTimeOffset_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0004F53C File Offset: 0x0004D73C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896264, XrefRangeEnd = 896293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<bool>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Boolean_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0004F590 File Offset: 0x0004D790
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896311, RefRangeEnd = 896312, XrefRangeStart = 896293, XrefRangeEnd = 896311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator long(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Int64_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0004F5E8 File Offset: 0x0004D7E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896312, XrefRangeEnd = 896339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<DateTime>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_DateTime_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0004F63C File Offset: 0x0004D83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896339, XrefRangeEnd = 896373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<DateTimeOffset>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_DateTimeOffset_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTimeOffset>(intPtr);
			}
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0004F690 File Offset: 0x0004D890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896373, XrefRangeEnd = 896402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<Decimal>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Decimal_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<Decimal>(intPtr);
			}
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x0004F6E4 File Offset: 0x0004D8E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896402, XrefRangeEnd = 896431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<double>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Double_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<double>(intPtr);
			}
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0004F738 File Offset: 0x0004D938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896431, XrefRangeEnd = 896452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<char>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Char_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<char>(intPtr);
			}
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0004F78C File Offset: 0x0004D98C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896470, RefRangeEnd = 896471, XrefRangeStart = 896452, XrefRangeEnd = 896470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator int(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Int32_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0004F7E4 File Offset: 0x0004D9E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896489, RefRangeEnd = 896490, XrefRangeStart = 896471, XrefRangeEnd = 896489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator short(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Int16_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0004F83C File Offset: 0x0004DA3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896508, RefRangeEnd = 896509, XrefRangeStart = 896490, XrefRangeEnd = 896508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator ushort(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt16_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0004F894 File Offset: 0x0004DA94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896527, RefRangeEnd = 896528, XrefRangeStart = 896509, XrefRangeEnd = 896527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator char(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Char_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0004F8EC File Offset: 0x0004DAEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896546, RefRangeEnd = 896547, XrefRangeStart = 896528, XrefRangeEnd = 896546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator byte(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Byte_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0004F944 File Offset: 0x0004DB44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896565, RefRangeEnd = 896566, XrefRangeStart = 896547, XrefRangeEnd = 896565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator sbyte(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_SByte_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0004F99C File Offset: 0x0004DB9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896566, XrefRangeEnd = 896587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<int>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Int32_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x0004F9F0 File Offset: 0x0004DBF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896587, XrefRangeEnd = 896608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<short>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Int16_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<short>(intPtr);
			}
		}

		// Token: 0x06000E1A RID: 3610 RVA: 0x0004FA44 File Offset: 0x0004DC44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896608, XrefRangeEnd = 896629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<ushort>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_UInt16_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<ushort>(intPtr);
			}
		}

		// Token: 0x06000E1B RID: 3611 RVA: 0x0004FA98 File Offset: 0x0004DC98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896629, XrefRangeEnd = 896650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<byte>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Byte_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<byte>(intPtr);
			}
		}

		// Token: 0x06000E1C RID: 3612 RVA: 0x0004FAEC File Offset: 0x0004DCEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896650, XrefRangeEnd = 896671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<sbyte>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_SByte_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<sbyte>(intPtr);
			}
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0004FB40 File Offset: 0x0004DD40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896689, RefRangeEnd = 896690, XrefRangeStart = 896671, XrefRangeEnd = 896689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator DateTime(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_DateTime_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0004FB98 File Offset: 0x0004DD98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896690, XrefRangeEnd = 896719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<long>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Int64_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<long>(intPtr);
			}
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0004FBEC File Offset: 0x0004DDEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896719, XrefRangeEnd = 896740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<float>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Single_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<float>(intPtr);
			}
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0004FC40 File Offset: 0x0004DE40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896758, RefRangeEnd = 896759, XrefRangeStart = 896740, XrefRangeEnd = 896758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Decimal(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Decimal_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0004FC98 File Offset: 0x0004DE98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896759, XrefRangeEnd = 896780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<uint>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_UInt32_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<uint>(intPtr);
			}
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x0004FCEC File Offset: 0x0004DEEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896780, XrefRangeEnd = 896809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<ulong>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_UInt64_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<ulong>(intPtr);
			}
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0004FD40 File Offset: 0x0004DF40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896827, RefRangeEnd = 896828, XrefRangeStart = 896809, XrefRangeEnd = 896827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator double(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Double_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0004FD98 File Offset: 0x0004DF98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896846, RefRangeEnd = 896847, XrefRangeStart = 896828, XrefRangeEnd = 896846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator float(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Single_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0004FDF0 File Offset: 0x0004DFF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896869, RefRangeEnd = 896870, XrefRangeStart = 896847, XrefRangeEnd = 896869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator string(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_String_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x0004FE44 File Offset: 0x0004E044
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896888, RefRangeEnd = 896889, XrefRangeStart = 896870, XrefRangeEnd = 896888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator uint(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt32_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x0004FE9C File Offset: 0x0004E09C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 896907, RefRangeEnd = 896908, XrefRangeStart = 896889, XrefRangeEnd = 896907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator ulong(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt64_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0004FEF4 File Offset: 0x0004E0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896908, XrefRangeEnd = 896934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Guid(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Guid_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x0004FF4C File Offset: 0x0004E14C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896934, XrefRangeEnd = 896966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<Guid>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Guid_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<Guid>(intPtr);
			}
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x0004FFA0 File Offset: 0x0004E1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896966, XrefRangeEnd = 896982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator TimeSpan(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_TimeSpan_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x0004FFF8 File Offset: 0x0004E1F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 896982, XrefRangeEnd = 897010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Nullable<TimeSpan>(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_TimeSpan_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x0005004C File Offset: 0x0004E24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897010, XrefRangeEnd = 897031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Uri(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Uri_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x000500AC File Offset: 0x0004E2AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897031, XrefRangeEnd = 897045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BigInteger ToBigInteger(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_ToBigInteger_Private_Static_BigInteger_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new BigInteger(intPtr);
			}
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x00050100 File Offset: 0x0004E300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897045, XrefRangeEnd = 897062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Nullable<BigInteger> ToBigIntegerNullable(JToken value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_ToBigIntegerNullable_Private_Static_Nullable_1_BigInteger_JToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<BigInteger>(intPtr);
			}
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00050154 File Offset: 0x0004E354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897062, XrefRangeEnd = 897065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x000501AC File Offset: 0x0004E3AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897065, XrefRangeEnd = 897071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<JToken> System_Collections_Generic_IEnumerable_Newtonsoft_Json_Linq_JToken__GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Newtonsoft_Json_Linq_JToken__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<JToken>>(intPtr3) : null;
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00050204 File Offset: 0x0004E404
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 897079, RefRangeEnd = 897084, XrefRangeStart = 897071, XrefRangeEnd = 897079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonReader CreateReader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_CreateReader_Public_JsonReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonReader>(intPtr3) : null;
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0005025C File Offset: 0x0004E45C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 897104, RefRangeEnd = 897106, XrefRangeStart = 897084, XrefRangeEnd = 897104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JToken FromObjectInternal(Object o, JsonSerializer jsonSerializer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(jsonSerializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_FromObjectInternal_Internal_Static_JToken_Object_JsonSerializer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x000502D4 File Offset: 0x0004E4D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 897111, RefRangeEnd = 897112, XrefRangeStart = 897106, XrefRangeEnd = 897111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JToken FromObject(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_FromObject_Public_Static_JToken_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x00050334 File Offset: 0x0004E534
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 897118, RefRangeEnd = 897121, XrefRangeStart = 897112, XrefRangeEnd = 897118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T ToObject<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.MethodInfoStoreGeneric_ToObject_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00050384 File Offset: 0x0004E584
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 897177, RefRangeEnd = 897179, XrefRangeStart = 897121, XrefRangeEnd = 897177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ToObject(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_ToObject_Public_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000E36 RID: 3638 RVA: 0x000503F4 File Offset: 0x0004E5F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 897185, RefRangeEnd = 897186, XrefRangeStart = 897179, XrefRangeEnd = 897185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T ToObject<T>(JsonSerializer jsonSerializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonSerializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.MethodInfoStoreGeneric_ToObject_Public_T_JsonSerializer_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x00050458 File Offset: 0x0004E658
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 897207, RefRangeEnd = 897209, XrefRangeStart = 897186, XrefRangeEnd = 897207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ToObject(Type objectType, JsonSerializer jsonSerializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(jsonSerializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_ToObject_Public_Object_Type_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x000504E0 File Offset: 0x0004E6E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 897213, RefRangeEnd = 897216, XrefRangeStart = 897209, XrefRangeEnd = 897213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JToken ReadFrom(JsonReader reader)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_ReadFrom_Public_Static_JToken_JsonReader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
			}
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x00050540 File Offset: 0x0004E740
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 897237, RefRangeEnd = 897238, XrefRangeStart = 897216, XrefRangeEnd = 897237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JToken ReadFrom(JsonReader reader, JsonLoadSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_ReadFrom_Public_Static_JToken_JsonReader_JsonLoadSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x000505B8 File Offset: 0x0004E7B8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 897250, RefRangeEnd = 897260, XrefRangeStart = 897238, XrefRangeEnd = 897250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLineInfo(IJsonLineInfo lineInfo, JsonLoadSettings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lineInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_SetLineInfo_Internal_Void_IJsonLineInfo_JsonLoadSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E3B RID: 3643 RVA: 0x0005062C File Offset: 0x0004E82C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897260, XrefRangeEnd = 897266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLineInfo(int lineNumber, int linePosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lineNumber;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_SetLineInfo_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00050694 File Offset: 0x0004E894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897266, XrefRangeEnd = 897269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Newtonsoft_Json_IJsonLineInfo_HasLineInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_Newtonsoft_Json_IJsonLineInfo_HasLineInfo_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x000506E4 File Offset: 0x0004E8E4
		public unsafe virtual int Newtonsoft.Json.IJsonLineInfo.LineNumber
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897269, XrefRangeEnd = 897272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_Newtonsoft_Json_IJsonLineInfo_get_LineNumber_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x00050734 File Offset: 0x0004E934
		public unsafe virtual int Newtonsoft.Json.IJsonLineInfo.LinePosition
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897272, XrefRangeEnd = 897275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_Newtonsoft_Json_IJsonLineInfo_get_LinePosition_Private_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00050784 File Offset: 0x0004E984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897275, XrefRangeEnd = 897287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject GetMetaObject(Expression parameter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JToken.NativeMethodInfoPtr_GetMetaObject_Protected_Virtual_New_DynamicMetaObject_Expression_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000E40 RID: 3648 RVA: 0x000507FC File Offset: 0x0004E9FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 712438, RefRangeEnd = 712439, XrefRangeStart = 712438, XrefRangeEnd = 712439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject System_Dynamic_IDynamicMetaObjectProvider_GetMetaObject(Expression parameter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_System_Dynamic_IDynamicMetaObjectProvider_GetMetaObject_Private_Virtual_Final_New_DynamicMetaObject_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0005086C File Offset: 0x0004EA6C
		[CallerCount(0)]
		public unsafe virtual Object System_ICloneable_Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x000508C4 File Offset: 0x0004EAC4
		[CallerCount(0)]
		public unsafe JToken DeepClone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_DeepClone_Public_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0005091C File Offset: 0x0004EB1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 897304, RefRangeEnd = 897306, XrefRangeStart = 897287, XrefRangeEnd = 897304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAnnotation(Object annotation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(annotation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_AddAnnotation_Public_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x00050978 File Offset: 0x0004EB78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 897321, RefRangeEnd = 897324, XrefRangeStart = 897306, XrefRangeEnd = 897321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Annotation<T>() where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.MethodInfoStoreGeneric_Annotation_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x000509C8 File Offset: 0x0004EBC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 897324, XrefRangeEnd = 897333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyAnnotations(JToken target, JToken source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.NativeMethodInfoPtr_CopyAnnotations_Internal_Void_JToken_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x00050A39 File Offset: 0x0004EC39
		public virtual void WriteTo(JsonWriter writer, params JsonConverter[] converters)
		{
			this.WriteTo(writer, new Il2CppReferenceArray<JsonConverter>(converters));
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x00050A4E File Offset: 0x0004EC4E
		public string ToString(Formatting formatting, params JsonConverter[] converters)
		{
			return this.ToString(formatting, new Il2CppReferenceArray<JsonConverter>(converters));
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00050A64 File Offset: 0x0004EC64
		// Note: this type is marked as 'beforefieldinit'.
		static JToken()
		{
			Il2CppClassPointerStore<JToken>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Linq", "JToken");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JToken>.NativeClassPtr);
			JToken.NativeFieldInfoPtr__parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "_parent");
			JToken.NativeFieldInfoPtr__previous = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "_previous");
			JToken.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "_next");
			JToken.NativeFieldInfoPtr__annotations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "_annotations");
			JToken.NativeFieldInfoPtr_BooleanTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "BooleanTypes");
			JToken.NativeFieldInfoPtr_NumberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "NumberTypes");
			JToken.NativeFieldInfoPtr_BigIntegerTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "BigIntegerTypes");
			JToken.NativeFieldInfoPtr_StringTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "StringTypes");
			JToken.NativeFieldInfoPtr_GuidTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "GuidTypes");
			JToken.NativeFieldInfoPtr_TimeSpanTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "TimeSpanTypes");
			JToken.NativeFieldInfoPtr_UriTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "UriTypes");
			JToken.NativeFieldInfoPtr_CharTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "CharTypes");
			JToken.NativeFieldInfoPtr_DateTimeTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "DateTimeTypes");
			JToken.NativeFieldInfoPtr_BytesTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken>.NativeClassPtr, "BytesTypes");
			JToken.NativeMethodInfoPtr_get_Parent_Public_get_JContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665166);
			JToken.NativeMethodInfoPtr_set_Parent_Internal_set_Void_JContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665167);
			JToken.NativeMethodInfoPtr_get_Root_Public_get_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665168);
			JToken.NativeMethodInfoPtr_CloneToken_Internal_Abstract_Virtual_New_JToken_JsonCloneSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665169);
			JToken.NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_JTokenType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665170);
			JToken.NativeMethodInfoPtr_get_HasValues_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665171);
			JToken.NativeMethodInfoPtr_get_Next_Public_get_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665172);
			JToken.NativeMethodInfoPtr_set_Next_Internal_set_Void_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665173);
			JToken.NativeMethodInfoPtr_get_Previous_Public_get_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665174);
			JToken.NativeMethodInfoPtr_set_Previous_Internal_set_Void_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665175);
			JToken.NativeMethodInfoPtr_get_Path_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665176);
			JToken.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665177);
			JToken.NativeMethodInfoPtr_get_First_Public_Virtual_New_get_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665178);
			JToken.NativeMethodInfoPtr_get_Last_Public_Virtual_New_get_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665179);
			JToken.NativeMethodInfoPtr_Children_Public_Virtual_New_JEnumerable_1_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665180);
			JToken.NativeMethodInfoPtr_Remove_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665181);
			JToken.NativeMethodInfoPtr_Replace_Public_Void_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665182);
			JToken.NativeMethodInfoPtr_WriteTo_Public_Abstract_Virtual_New_Void_JsonWriter_Il2CppReferenceArray_1_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665183);
			JToken.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665184);
			JToken.NativeMethodInfoPtr_ToString_Public_String_Formatting_Il2CppReferenceArray_1_JsonConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665185);
			JToken.NativeMethodInfoPtr_EnsureValue_Private_Static_JValue_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665186);
			JToken.NativeMethodInfoPtr_GetType_Private_Static_String_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665187);
			JToken.NativeMethodInfoPtr_ValidateToken_Private_Static_Boolean_JToken_Il2CppStructArray_1_JTokenType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665188);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Boolean_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665189);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_DateTimeOffset_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665190);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Boolean_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665191);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Int64_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665192);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_DateTime_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665193);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_DateTimeOffset_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665194);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Decimal_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665195);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Double_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665196);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Char_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665197);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Int32_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665198);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Int16_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665199);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt16_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665200);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Char_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665201);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Byte_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665202);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_SByte_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665203);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Int32_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665204);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Int16_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665205);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_UInt16_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665206);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Byte_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665207);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_SByte_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665208);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_DateTime_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665209);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Int64_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665210);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Single_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665211);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Decimal_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665212);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_UInt32_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665213);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_UInt64_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665214);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Double_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665215);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Single_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665216);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_String_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665217);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt32_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665218);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt64_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665219);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Guid_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665220);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Guid_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665221);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_TimeSpan_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665222);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_TimeSpan_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665223);
			JToken.NativeMethodInfoPtr_op_Explicit_Public_Static_Uri_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665224);
			JToken.NativeMethodInfoPtr_ToBigInteger_Private_Static_BigInteger_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665225);
			JToken.NativeMethodInfoPtr_ToBigIntegerNullable_Private_Static_Nullable_1_BigInteger_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665226);
			JToken.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665227);
			JToken.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Newtonsoft_Json_Linq_JToken__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665228);
			JToken.NativeMethodInfoPtr_CreateReader_Public_JsonReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665229);
			JToken.NativeMethodInfoPtr_FromObjectInternal_Internal_Static_JToken_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665230);
			JToken.NativeMethodInfoPtr_FromObject_Public_Static_JToken_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665231);
			JToken.NativeMethodInfoPtr_ToObject_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665232);
			JToken.NativeMethodInfoPtr_ToObject_Public_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665233);
			JToken.NativeMethodInfoPtr_ToObject_Public_T_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665234);
			JToken.NativeMethodInfoPtr_ToObject_Public_Object_Type_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665235);
			JToken.NativeMethodInfoPtr_ReadFrom_Public_Static_JToken_JsonReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665236);
			JToken.NativeMethodInfoPtr_ReadFrom_Public_Static_JToken_JsonReader_JsonLoadSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665237);
			JToken.NativeMethodInfoPtr_SetLineInfo_Internal_Void_IJsonLineInfo_JsonLoadSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665238);
			JToken.NativeMethodInfoPtr_SetLineInfo_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665239);
			JToken.NativeMethodInfoPtr_Newtonsoft_Json_IJsonLineInfo_HasLineInfo_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665240);
			JToken.NativeMethodInfoPtr_Newtonsoft_Json_IJsonLineInfo_get_LineNumber_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665241);
			JToken.NativeMethodInfoPtr_Newtonsoft_Json_IJsonLineInfo_get_LinePosition_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665242);
			JToken.NativeMethodInfoPtr_GetMetaObject_Protected_Virtual_New_DynamicMetaObject_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665243);
			JToken.NativeMethodInfoPtr_System_Dynamic_IDynamicMetaObjectProvider_GetMetaObject_Private_Virtual_Final_New_DynamicMetaObject_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665244);
			JToken.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665245);
			JToken.NativeMethodInfoPtr_DeepClone_Public_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665246);
			JToken.NativeMethodInfoPtr_AddAnnotation_Public_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665247);
			JToken.NativeMethodInfoPtr_Annotation_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665248);
			JToken.NativeMethodInfoPtr_CopyAnnotations_Internal_Void_JToken_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken>.NativeClassPtr, 100665249);
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JToken(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x0005123C File Offset: 0x0004F43C
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x00051270 File Offset: 0x0004F470
		public unsafe JContainer _parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.NativeFieldInfoPtr__parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JContainer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.NativeFieldInfoPtr__parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00051298 File Offset: 0x0004F498
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x000512CC File Offset: 0x0004F4CC
		public unsafe JToken _previous
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.NativeFieldInfoPtr__previous);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.NativeFieldInfoPtr__previous), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x000512F4 File Offset: 0x0004F4F4
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x00051328 File Offset: 0x0004F528
		public unsafe JToken _next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.NativeFieldInfoPtr__next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x00051350 File Offset: 0x0004F550
		// (set) Token: 0x06000E51 RID: 3665 RVA: 0x00051384 File Offset: 0x0004F584
		public unsafe Object _annotations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.NativeFieldInfoPtr__annotations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.NativeFieldInfoPtr__annotations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x000513AC File Offset: 0x0004F5AC
		// (set) Token: 0x06000E53 RID: 3667 RVA: 0x000513D7 File Offset: 0x0004F5D7
		public unsafe static Il2CppStructArray<JTokenType> BooleanTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_BooleanTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_BooleanTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x000513EC File Offset: 0x0004F5EC
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x00051417 File Offset: 0x0004F617
		public unsafe static Il2CppStructArray<JTokenType> NumberTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_NumberTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_NumberTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0005142C File Offset: 0x0004F62C
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x00051457 File Offset: 0x0004F657
		public unsafe static Il2CppStructArray<JTokenType> BigIntegerTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_BigIntegerTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_BigIntegerTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x0005146C File Offset: 0x0004F66C
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x00051497 File Offset: 0x0004F697
		public unsafe static Il2CppStructArray<JTokenType> StringTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_StringTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_StringTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x000514AC File Offset: 0x0004F6AC
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x000514D7 File Offset: 0x0004F6D7
		public unsafe static Il2CppStructArray<JTokenType> GuidTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_GuidTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_GuidTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x000514EC File Offset: 0x0004F6EC
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x00051517 File Offset: 0x0004F717
		public unsafe static Il2CppStructArray<JTokenType> TimeSpanTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_TimeSpanTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_TimeSpanTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x0005152C File Offset: 0x0004F72C
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x00051557 File Offset: 0x0004F757
		public unsafe static Il2CppStructArray<JTokenType> UriTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_UriTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_UriTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x0005156C File Offset: 0x0004F76C
		// (set) Token: 0x06000E61 RID: 3681 RVA: 0x00051597 File Offset: 0x0004F797
		public unsafe static Il2CppStructArray<JTokenType> CharTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_CharTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_CharTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x000515AC File Offset: 0x0004F7AC
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x000515D7 File Offset: 0x0004F7D7
		public unsafe static Il2CppStructArray<JTokenType> DateTimeTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_DateTimeTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_DateTimeTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x000515EC File Offset: 0x0004F7EC
		// (set) Token: 0x06000E65 RID: 3685 RVA: 0x00051617 File Offset: 0x0004F817
		public unsafe static Il2CppStructArray<JTokenType> BytesTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JToken.NativeFieldInfoPtr_BytesTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<JTokenType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JToken.NativeFieldInfoPtr_BytesTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AA4 RID: 2724
		private static readonly IntPtr NativeFieldInfoPtr__parent;

		// Token: 0x04000AA5 RID: 2725
		private static readonly IntPtr NativeFieldInfoPtr__previous;

		// Token: 0x04000AA6 RID: 2726
		private static readonly IntPtr NativeFieldInfoPtr__next;

		// Token: 0x04000AA7 RID: 2727
		private static readonly IntPtr NativeFieldInfoPtr__annotations;

		// Token: 0x04000AA8 RID: 2728
		private static readonly IntPtr NativeFieldInfoPtr_BooleanTypes;

		// Token: 0x04000AA9 RID: 2729
		private static readonly IntPtr NativeFieldInfoPtr_NumberTypes;

		// Token: 0x04000AAA RID: 2730
		private static readonly IntPtr NativeFieldInfoPtr_BigIntegerTypes;

		// Token: 0x04000AAB RID: 2731
		private static readonly IntPtr NativeFieldInfoPtr_StringTypes;

		// Token: 0x04000AAC RID: 2732
		private static readonly IntPtr NativeFieldInfoPtr_GuidTypes;

		// Token: 0x04000AAD RID: 2733
		private static readonly IntPtr NativeFieldInfoPtr_TimeSpanTypes;

		// Token: 0x04000AAE RID: 2734
		private static readonly IntPtr NativeFieldInfoPtr_UriTypes;

		// Token: 0x04000AAF RID: 2735
		private static readonly IntPtr NativeFieldInfoPtr_CharTypes;

		// Token: 0x04000AB0 RID: 2736
		private static readonly IntPtr NativeFieldInfoPtr_DateTimeTypes;

		// Token: 0x04000AB1 RID: 2737
		private static readonly IntPtr NativeFieldInfoPtr_BytesTypes;

		// Token: 0x04000AB2 RID: 2738
		private static readonly IntPtr NativeMethodInfoPtr_get_Parent_Public_get_JContainer_0;

		// Token: 0x04000AB3 RID: 2739
		private static readonly IntPtr NativeMethodInfoPtr_set_Parent_Internal_set_Void_JContainer_0;

		// Token: 0x04000AB4 RID: 2740
		private static readonly IntPtr NativeMethodInfoPtr_get_Root_Public_get_JToken_0;

		// Token: 0x04000AB5 RID: 2741
		private static readonly IntPtr NativeMethodInfoPtr_CloneToken_Internal_Abstract_Virtual_New_JToken_JsonCloneSettings_0;

		// Token: 0x04000AB6 RID: 2742
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Abstract_Virtual_New_get_JTokenType_0;

		// Token: 0x04000AB7 RID: 2743
		private static readonly IntPtr NativeMethodInfoPtr_get_HasValues_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000AB8 RID: 2744
		private static readonly IntPtr NativeMethodInfoPtr_get_Next_Public_get_JToken_0;

		// Token: 0x04000AB9 RID: 2745
		private static readonly IntPtr NativeMethodInfoPtr_set_Next_Internal_set_Void_JToken_0;

		// Token: 0x04000ABA RID: 2746
		private static readonly IntPtr NativeMethodInfoPtr_get_Previous_Public_get_JToken_0;

		// Token: 0x04000ABB RID: 2747
		private static readonly IntPtr NativeMethodInfoPtr_set_Previous_Internal_set_Void_JToken_0;

		// Token: 0x04000ABC RID: 2748
		private static readonly IntPtr NativeMethodInfoPtr_get_Path_Public_get_String_0;

		// Token: 0x04000ABD RID: 2749
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000ABE RID: 2750
		private static readonly IntPtr NativeMethodInfoPtr_get_First_Public_Virtual_New_get_JToken_0;

		// Token: 0x04000ABF RID: 2751
		private static readonly IntPtr NativeMethodInfoPtr_get_Last_Public_Virtual_New_get_JToken_0;

		// Token: 0x04000AC0 RID: 2752
		private static readonly IntPtr NativeMethodInfoPtr_Children_Public_Virtual_New_JEnumerable_1_JToken_0;

		// Token: 0x04000AC1 RID: 2753
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_0;

		// Token: 0x04000AC2 RID: 2754
		private static readonly IntPtr NativeMethodInfoPtr_Replace_Public_Void_JToken_0;

		// Token: 0x04000AC3 RID: 2755
		private static readonly IntPtr NativeMethodInfoPtr_WriteTo_Public_Abstract_Virtual_New_Void_JsonWriter_Il2CppReferenceArray_1_JsonConverter_0;

		// Token: 0x04000AC4 RID: 2756
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000AC5 RID: 2757
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_Formatting_Il2CppReferenceArray_1_JsonConverter_0;

		// Token: 0x04000AC6 RID: 2758
		private static readonly IntPtr NativeMethodInfoPtr_EnsureValue_Private_Static_JValue_JToken_0;

		// Token: 0x04000AC7 RID: 2759
		private static readonly IntPtr NativeMethodInfoPtr_GetType_Private_Static_String_JToken_0;

		// Token: 0x04000AC8 RID: 2760
		private static readonly IntPtr NativeMethodInfoPtr_ValidateToken_Private_Static_Boolean_JToken_Il2CppStructArray_1_JTokenType_Boolean_0;

		// Token: 0x04000AC9 RID: 2761
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Boolean_JToken_0;

		// Token: 0x04000ACA RID: 2762
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_DateTimeOffset_JToken_0;

		// Token: 0x04000ACB RID: 2763
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Boolean_JToken_0;

		// Token: 0x04000ACC RID: 2764
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Int64_JToken_0;

		// Token: 0x04000ACD RID: 2765
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_DateTime_JToken_0;

		// Token: 0x04000ACE RID: 2766
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_DateTimeOffset_JToken_0;

		// Token: 0x04000ACF RID: 2767
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Decimal_JToken_0;

		// Token: 0x04000AD0 RID: 2768
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Double_JToken_0;

		// Token: 0x04000AD1 RID: 2769
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Char_JToken_0;

		// Token: 0x04000AD2 RID: 2770
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Int32_JToken_0;

		// Token: 0x04000AD3 RID: 2771
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Int16_JToken_0;

		// Token: 0x04000AD4 RID: 2772
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_UInt16_JToken_0;

		// Token: 0x04000AD5 RID: 2773
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Char_JToken_0;

		// Token: 0x04000AD6 RID: 2774
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Byte_JToken_0;

		// Token: 0x04000AD7 RID: 2775
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_SByte_JToken_0;

		// Token: 0x04000AD8 RID: 2776
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Int32_JToken_0;

		// Token: 0x04000AD9 RID: 2777
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Int16_JToken_0;

		// Token: 0x04000ADA RID: 2778
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_UInt16_JToken_0;

		// Token: 0x04000ADB RID: 2779
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Byte_JToken_0;

		// Token: 0x04000ADC RID: 2780
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_SByte_JToken_0;

		// Token: 0x04000ADD RID: 2781
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_DateTime_JToken_0;

		// Token: 0x04000ADE RID: 2782
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Int64_JToken_0;

		// Token: 0x04000ADF RID: 2783
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Single_JToken_0;

		// Token: 0x04000AE0 RID: 2784
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Decimal_JToken_0;

		// Token: 0x04000AE1 RID: 2785
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_UInt32_JToken_0;

		// Token: 0x04000AE2 RID: 2786
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_UInt64_JToken_0;

		// Token: 0x04000AE3 RID: 2787
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Double_JToken_0;

		// Token: 0x04000AE4 RID: 2788
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Single_JToken_0;

		// Token: 0x04000AE5 RID: 2789
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_String_JToken_0;

		// Token: 0x04000AE6 RID: 2790
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_UInt32_JToken_0;

		// Token: 0x04000AE7 RID: 2791
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_UInt64_JToken_0;

		// Token: 0x04000AE8 RID: 2792
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Guid_JToken_0;

		// Token: 0x04000AE9 RID: 2793
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_Guid_JToken_0;

		// Token: 0x04000AEA RID: 2794
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_TimeSpan_JToken_0;

		// Token: 0x04000AEB RID: 2795
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Nullable_1_TimeSpan_JToken_0;

		// Token: 0x04000AEC RID: 2796
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Uri_JToken_0;

		// Token: 0x04000AED RID: 2797
		private static readonly IntPtr NativeMethodInfoPtr_ToBigInteger_Private_Static_BigInteger_JToken_0;

		// Token: 0x04000AEE RID: 2798
		private static readonly IntPtr NativeMethodInfoPtr_ToBigIntegerNullable_Private_Static_Nullable_1_BigInteger_JToken_0;

		// Token: 0x04000AEF RID: 2799
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04000AF0 RID: 2800
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_Newtonsoft_Json_Linq_JToken__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_JToken_0;

		// Token: 0x04000AF1 RID: 2801
		private static readonly IntPtr NativeMethodInfoPtr_CreateReader_Public_JsonReader_0;

		// Token: 0x04000AF2 RID: 2802
		private static readonly IntPtr NativeMethodInfoPtr_FromObjectInternal_Internal_Static_JToken_Object_JsonSerializer_0;

		// Token: 0x04000AF3 RID: 2803
		private static readonly IntPtr NativeMethodInfoPtr_FromObject_Public_Static_JToken_Object_0;

		// Token: 0x04000AF4 RID: 2804
		private static readonly IntPtr NativeMethodInfoPtr_ToObject_Public_T_0;

		// Token: 0x04000AF5 RID: 2805
		private static readonly IntPtr NativeMethodInfoPtr_ToObject_Public_Object_Type_0;

		// Token: 0x04000AF6 RID: 2806
		private static readonly IntPtr NativeMethodInfoPtr_ToObject_Public_T_JsonSerializer_0;

		// Token: 0x04000AF7 RID: 2807
		private static readonly IntPtr NativeMethodInfoPtr_ToObject_Public_Object_Type_JsonSerializer_0;

		// Token: 0x04000AF8 RID: 2808
		private static readonly IntPtr NativeMethodInfoPtr_ReadFrom_Public_Static_JToken_JsonReader_0;

		// Token: 0x04000AF9 RID: 2809
		private static readonly IntPtr NativeMethodInfoPtr_ReadFrom_Public_Static_JToken_JsonReader_JsonLoadSettings_0;

		// Token: 0x04000AFA RID: 2810
		private static readonly IntPtr NativeMethodInfoPtr_SetLineInfo_Internal_Void_IJsonLineInfo_JsonLoadSettings_0;

		// Token: 0x04000AFB RID: 2811
		private static readonly IntPtr NativeMethodInfoPtr_SetLineInfo_Internal_Void_Int32_Int32_0;

		// Token: 0x04000AFC RID: 2812
		private static readonly IntPtr NativeMethodInfoPtr_Newtonsoft_Json_IJsonLineInfo_HasLineInfo_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04000AFD RID: 2813
		private static readonly IntPtr NativeMethodInfoPtr_Newtonsoft_Json_IJsonLineInfo_get_LineNumber_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000AFE RID: 2814
		private static readonly IntPtr NativeMethodInfoPtr_Newtonsoft_Json_IJsonLineInfo_get_LinePosition_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000AFF RID: 2815
		private static readonly IntPtr NativeMethodInfoPtr_GetMetaObject_Protected_Virtual_New_DynamicMetaObject_Expression_0;

		// Token: 0x04000B00 RID: 2816
		private static readonly IntPtr NativeMethodInfoPtr_System_Dynamic_IDynamicMetaObjectProvider_GetMetaObject_Private_Virtual_Final_New_DynamicMetaObject_Expression_0;

		// Token: 0x04000B01 RID: 2817
		private static readonly IntPtr NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0;

		// Token: 0x04000B02 RID: 2818
		private static readonly IntPtr NativeMethodInfoPtr_DeepClone_Public_JToken_0;

		// Token: 0x04000B03 RID: 2819
		private static readonly IntPtr NativeMethodInfoPtr_AddAnnotation_Public_Void_Object_0;

		// Token: 0x04000B04 RID: 2820
		private static readonly IntPtr NativeMethodInfoPtr_Annotation_Public_T_0;

		// Token: 0x04000B05 RID: 2821
		private static readonly IntPtr NativeMethodInfoPtr_CopyAnnotations_Internal_Void_JToken_JToken_0;

		// Token: 0x02000117 RID: 279
		public class LineInfoAnnotation : Object
		{
			// Token: 0x06000E66 RID: 3686 RVA: 0x0005162C File Offset: 0x0004F82C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 649569, RefRangeEnd = 649570, XrefRangeStart = 649569, XrefRangeEnd = 649570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LineInfoAnnotation(int lineNumber, int linePosition)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JToken.LineInfoAnnotation>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref lineNumber;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JToken.LineInfoAnnotation.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E67 RID: 3687 RVA: 0x0005169C File Offset: 0x0004F89C
			// Note: this type is marked as 'beforefieldinit'.
			static LineInfoAnnotation()
			{
				Il2CppClassPointerStore<JToken.LineInfoAnnotation>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JToken>.NativeClassPtr, "LineInfoAnnotation");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JToken.LineInfoAnnotation>.NativeClassPtr);
				JToken.LineInfoAnnotation.NativeFieldInfoPtr_LineNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken.LineInfoAnnotation>.NativeClassPtr, "LineNumber");
				JToken.LineInfoAnnotation.NativeFieldInfoPtr_LinePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JToken.LineInfoAnnotation>.NativeClassPtr, "LinePosition");
				JToken.LineInfoAnnotation.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JToken.LineInfoAnnotation>.NativeClassPtr, 100665251);
			}

			// Token: 0x06000E68 RID: 3688 RVA: 0x00002B3B File Offset: 0x00000D3B
			public LineInfoAnnotation(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003D0 RID: 976
			// (get) Token: 0x06000E69 RID: 3689 RVA: 0x00051704 File Offset: 0x0004F904
			// (set) Token: 0x06000E6A RID: 3690 RVA: 0x0005172C File Offset: 0x0004F92C
			public unsafe int LineNumber
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.LineInfoAnnotation.NativeFieldInfoPtr_LineNumber);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.LineInfoAnnotation.NativeFieldInfoPtr_LineNumber)) = value;
				}
			}

			// Token: 0x170003D1 RID: 977
			// (get) Token: 0x06000E6B RID: 3691 RVA: 0x00051750 File Offset: 0x0004F950
			// (set) Token: 0x06000E6C RID: 3692 RVA: 0x00051778 File Offset: 0x0004F978
			public unsafe int LinePosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.LineInfoAnnotation.NativeFieldInfoPtr_LinePosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JToken.LineInfoAnnotation.NativeFieldInfoPtr_LinePosition)) = value;
				}
			}

			// Token: 0x04000B06 RID: 2822
			private static readonly IntPtr NativeFieldInfoPtr_LineNumber;

			// Token: 0x04000B07 RID: 2823
			private static readonly IntPtr NativeFieldInfoPtr_LinePosition;

			// Token: 0x04000B08 RID: 2824
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;
		}

		// Token: 0x02000118 RID: 280
		private sealed class MethodInfoStoreGeneric_ToObject_Public_T_0<T>
		{
			// Token: 0x04000B09 RID: 2825
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JToken.NativeMethodInfoPtr_ToObject_Public_T_0, Il2CppClassPointerStore<JToken>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000119 RID: 281
		private sealed class MethodInfoStoreGeneric_ToObject_Public_T_JsonSerializer_0<T>
		{
			// Token: 0x04000B0A RID: 2826
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JToken.NativeMethodInfoPtr_ToObject_Public_T_JsonSerializer_0, Il2CppClassPointerStore<JToken>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200011A RID: 282
		private sealed class MethodInfoStoreGeneric_Annotation_Public_T_0<T>
		{
			// Token: 0x04000B0B RID: 2827
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JToken.NativeMethodInfoPtr_Annotation_Public_T_0, Il2CppClassPointerStore<JToken>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
