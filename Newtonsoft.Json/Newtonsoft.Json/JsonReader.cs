using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	// Token: 0x02000026 RID: 38
	public class JsonReader : Object
	{
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000669C File Offset: 0x0000489C
		public unsafe JsonReader.State CurrentState
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_get_CurrentState_Protected_get_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000066EC File Offset: 0x000048EC
		// (set) Token: 0x06000103 RID: 259 RVA: 0x0000673C File Offset: 0x0000493C
		public unsafe bool CloseInput
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_get_CloseInput_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_set_CloseInput_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00006790 File Offset: 0x00004990
		// (set) Token: 0x06000105 RID: 261 RVA: 0x000067E0 File Offset: 0x000049E0
		public unsafe bool SupportMultipleContent
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_get_SupportMultipleContent_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_set_SupportMultipleContent_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00006834 File Offset: 0x00004A34
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00006884 File Offset: 0x00004A84
		public unsafe DateTimeZoneHandling DateTimeZoneHandling
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_get_DateTimeZoneHandling_Public_get_DateTimeZoneHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 878721, RefRangeEnd = 878725, XrefRangeStart = 878721, XrefRangeEnd = 878721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_set_DateTimeZoneHandling_Public_set_Void_DateTimeZoneHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000108 RID: 264 RVA: 0x000068D8 File Offset: 0x00004AD8
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00006928 File Offset: 0x00004B28
		public unsafe DateParseHandling DateParseHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_get_DateParseHandling_Public_get_DateParseHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 878725, RefRangeEnd = 878729, XrefRangeStart = 878725, XrefRangeEnd = 878725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_set_DateParseHandling_Public_set_Void_DateParseHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000697C File Offset: 0x00004B7C
		// (set) Token: 0x0600010B RID: 267 RVA: 0x000069CC File Offset: 0x00004BCC
		public unsafe FloatParseHandling FloatParseHandling
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_get_FloatParseHandling_Public_get_FloatParseHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 878729, RefRangeEnd = 878733, XrefRangeStart = 878729, XrefRangeEnd = 878729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_set_FloatParseHandling_Public_set_Void_FloatParseHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00006A20 File Offset: 0x00004C20
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00006A6C File Offset: 0x00004C6C
		public unsafe string DateFormatString
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_get_DateFormatString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_set_DateFormatString_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00006AC8 File Offset: 0x00004CC8
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00006B14 File Offset: 0x00004D14
		public unsafe Nullable<int> MaxDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_get_MaxDepth_Public_get_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 878735, RefRangeEnd = 878741, XrefRangeStart = 878733, XrefRangeEnd = 878735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_set_MaxDepth_Public_set_Void_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00006B74 File Offset: 0x00004D74
		public unsafe virtual JsonToken TokenType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_get_TokenType_Public_Virtual_New_get_JsonToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00006BD0 File Offset: 0x00004DD0
		public unsafe virtual Object Value
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_get_Value_Public_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00006C34 File Offset: 0x00004E34
		public unsafe virtual Type ValueType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878741, XrefRangeEnd = 878742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_get_ValueType_Public_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00006C98 File Offset: 0x00004E98
		public unsafe virtual int Depth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878742, XrefRangeEnd = 878745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_get_Depth_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00006CF4 File Offset: 0x00004EF4
		public unsafe virtual string Path
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 878754, RefRangeEnd = 878755, XrefRangeStart = 878745, XrefRangeEnd = 878754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_get_Path_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00006D4C File Offset: 0x00004F4C
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00006DA4 File Offset: 0x00004FA4
		public unsafe CultureInfo Culture
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 878759, RefRangeEnd = 878764, XrefRangeStart = 878755, XrefRangeEnd = 878759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_get_Culture_Public_get_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_set_Culture_Public_set_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00006E00 File Offset: 0x00005000
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878769, RefRangeEnd = 878770, XrefRangeStart = 878764, XrefRangeEnd = 878769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonPosition GetPosition(int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref depth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_GetPosition_Internal_JsonPosition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new JsonPosition(intPtr);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00006E60 File Offset: 0x00005060
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 878774, RefRangeEnd = 878778, XrefRangeStart = 878770, XrefRangeEnd = 878774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonReader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonReader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00006EAC File Offset: 0x000050AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 878804, RefRangeEnd = 878809, XrefRangeStart = 878778, XrefRangeEnd = 878804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(JsonContainerType value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_Push_Private_Void_JsonContainerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00006F00 File Offset: 0x00005100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878809, XrefRangeEnd = 878820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonContainerType Pop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_Pop_Private_JsonContainerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006F50 File Offset: 0x00005150
		[CallerCount(0)]
		public unsafe JsonContainerType Peek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_Peek_Private_JsonContainerType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006FA0 File Offset: 0x000051A0
		[CallerCount(0)]
		public unsafe virtual bool Read()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_Read_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00006FFC File Offset: 0x000051FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878820, XrefRangeEnd = 878854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Nullable<int> ReadAsInt32()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_ReadAsInt32_Public_Virtual_New_Nullable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<int>(intPtr);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00007054 File Offset: 0x00005254
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 878868, RefRangeEnd = 878870, XrefRangeStart = 878854, XrefRangeEnd = 878868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Nullable<int> ReadInt32String(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadInt32String_Internal_Nullable_1_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<int>(intPtr);
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000070B8 File Offset: 0x000052B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878870, XrefRangeEnd = 878880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string ReadAsString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_ReadAsString_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00007110 File Offset: 0x00005310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878880, XrefRangeEnd = 878908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<byte> ReadAsBytes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_ReadAsBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00007174 File Offset: 0x00005374
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878922, RefRangeEnd = 878923, XrefRangeStart = 878908, XrefRangeEnd = 878922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> ReadArrayIntoByteArray()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadArrayIntoByteArray_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000071CC File Offset: 0x000053CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 878933, RefRangeEnd = 878934, XrefRangeStart = 878923, XrefRangeEnd = 878933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadArrayElementIntoByteArrayReportDone(List<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadArrayElementIntoByteArrayReportDone_Private_Boolean_List_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00007234 File Offset: 0x00005434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878934, XrefRangeEnd = 878962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Nullable<double> ReadAsDouble()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_ReadAsDouble_Public_Virtual_New_Nullable_1_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<double>(intPtr);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000728C File Offset: 0x0000548C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878962, XrefRangeEnd = 878979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Nullable<double> ReadDoubleString(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadDoubleString_Internal_Nullable_1_Double_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<double>(intPtr);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000072F0 File Offset: 0x000054F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 878979, XrefRangeEnd = 879004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Nullable<bool> ReadAsBoolean()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_ReadAsBoolean_Public_Virtual_New_Nullable_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<bool>(intPtr);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00007348 File Offset: 0x00005548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879004, XrefRangeEnd = 879016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Nullable<bool> ReadBooleanString(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadBooleanString_Internal_Nullable_1_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000073AC File Offset: 0x000055AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879016, XrefRangeEnd = 879050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Nullable<Decimal> ReadAsDecimal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_ReadAsDecimal_Public_Virtual_New_Nullable_1_Decimal_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<Decimal>(intPtr);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00007404 File Offset: 0x00005604
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 879076, RefRangeEnd = 879077, XrefRangeStart = 879050, XrefRangeEnd = 879076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Nullable<Decimal> ReadDecimalString(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadDecimalString_Internal_Nullable_1_Decimal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<Decimal>(intPtr);
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007468 File Offset: 0x00005668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879077, XrefRangeEnd = 879095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Nullable<DateTime> ReadAsDateTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_ReadAsDateTime_Public_Virtual_New_Nullable_1_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<DateTime>(intPtr);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000074C0 File Offset: 0x000056C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879095, XrefRangeEnd = 879122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Nullable<DateTime> ReadDateTimeString(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadDateTimeString_Internal_Nullable_1_DateTime_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTime>(intPtr);
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00007524 File Offset: 0x00005724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879122, XrefRangeEnd = 879138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Nullable<DateTimeOffset> ReadAsDateTimeOffset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_ReadAsDateTimeOffset_Public_Virtual_New_Nullable_1_DateTimeOffset_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<DateTimeOffset>(intPtr);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000757C File Offset: 0x0000577C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879138, XrefRangeEnd = 879167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Nullable<DateTimeOffset> ReadDateTimeOffsetString(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadDateTimeOffsetString_Internal_Nullable_1_DateTimeOffset_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<DateTimeOffset>(intPtr);
			}
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000075E0 File Offset: 0x000057E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 879167, RefRangeEnd = 879169, XrefRangeStart = 879167, XrefRangeEnd = 879167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReaderReadAndAssert()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReaderReadAndAssert_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00007624 File Offset: 0x00005824
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 879172, RefRangeEnd = 879173, XrefRangeStart = 879169, XrefRangeEnd = 879172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonReaderException CreateUnexpectedEndException()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_CreateUnexpectedEndException_Internal_JsonReaderException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonReaderException>(intPtr3) : null;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000767C File Offset: 0x0000587C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 879183, RefRangeEnd = 879184, XrefRangeStart = 879173, XrefRangeEnd = 879183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadIntoWrappedTypeObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadIntoWrappedTypeObject_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000076C0 File Offset: 0x000058C0
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 879185, RefRangeEnd = 879203, XrefRangeStart = 879184, XrefRangeEnd = 879185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Skip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_Skip_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00007704 File Offset: 0x00005904
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 879204, RefRangeEnd = 879209, XrefRangeStart = 879203, XrefRangeEnd = 879204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetToken(JsonToken newToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newToken;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_SetToken_Protected_Void_JsonToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007758 File Offset: 0x00005958
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 879210, RefRangeEnd = 879220, XrefRangeStart = 879209, XrefRangeEnd = 879210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetToken(JsonToken newToken, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newToken;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_SetToken_Protected_Void_JsonToken_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000077C4 File Offset: 0x000059C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 879240, RefRangeEnd = 879243, XrefRangeStart = 879220, XrefRangeEnd = 879240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetToken(JsonToken newToken, Object value, bool updateIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newToken;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref updateIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_SetToken_Protected_Void_JsonToken_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00007844 File Offset: 0x00005A44
		[CallerCount(0)]
		public unsafe void SetPostValueState(bool updateIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref updateIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_SetPostValueState_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00007898 File Offset: 0x00005A98
		[CallerCount(0)]
		public unsafe void UpdateScopeWithFinishedValue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_UpdateScopeWithFinishedValue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000078DC File Offset: 0x00005ADC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 879256, RefRangeEnd = 879261, XrefRangeStart = 879243, XrefRangeEnd = 879256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateEnd(JsonToken endToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref endToken;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ValidateEnd_Private_Void_JsonToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007930 File Offset: 0x00005B30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 879261, RefRangeEnd = 879263, XrefRangeStart = 879261, XrefRangeEnd = 879261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateBasedOnCurrent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_SetStateBasedOnCurrent_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007974 File Offset: 0x00005B74
		[CallerCount(0)]
		public unsafe void SetFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_SetFinished_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000079B8 File Offset: 0x00005BB8
		[CallerCount(0)]
		public unsafe JsonContainerType GetTypeForCloseToken(JsonToken token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_GetTypeForCloseToken_Private_JsonContainerType_JsonToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007A1C File Offset: 0x00005C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879263, XrefRangeEnd = 879267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00007A60 File Offset: 0x00005C60
		[CallerCount(0)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00007AC0 File Offset: 0x00005CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 879267, XrefRangeEnd = 879268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonReader.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00007B10 File Offset: 0x00005D10
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 879268, RefRangeEnd = 879313, XrefRangeStart = 879268, XrefRangeEnd = 879268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadAndAssert()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadAndAssert_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007B54 File Offset: 0x00005D54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 879314, RefRangeEnd = 879316, XrefRangeStart = 879313, XrefRangeEnd = 879314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadForTypeAndAssert(JsonContract contract, bool hasConverter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasConverter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadForTypeAndAssert_Internal_Void_JsonContract_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007BC0 File Offset: 0x00005DC0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 879318, RefRangeEnd = 879325, XrefRangeStart = 879316, XrefRangeEnd = 879318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadForType(JsonContract contract, bool hasConverter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasConverter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadForType_Internal_Boolean_JsonContract_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00007C3C File Offset: 0x00005E3C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 879326, RefRangeEnd = 879330, XrefRangeStart = 879325, XrefRangeEnd = 879326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadAndMoveToContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_ReadAndMoveToContent_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00007C8C File Offset: 0x00005E8C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 879331, RefRangeEnd = 879337, XrefRangeStart = 879330, XrefRangeEnd = 879331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveToContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_MoveToContent_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00007CDC File Offset: 0x00005EDC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 879337, RefRangeEnd = 879345, XrefRangeStart = 879337, XrefRangeEnd = 879337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonToken GetContentToken()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonReader.NativeMethodInfoPtr_GetContentToken_Private_JsonToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00007D2C File Offset: 0x00005F2C
		// Note: this type is marked as 'beforefieldinit'.
		static JsonReader()
		{
			Il2CppClassPointerStore<JsonReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json", "JsonReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonReader>.NativeClassPtr);
			JsonReader.NativeFieldInfoPtr__tokenType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_tokenType");
			JsonReader.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_value");
			JsonReader.NativeFieldInfoPtr__quoteChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_quoteChar");
			JsonReader.NativeFieldInfoPtr__currentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_currentState");
			JsonReader.NativeFieldInfoPtr__currentPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_currentPosition");
			JsonReader.NativeFieldInfoPtr__culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_culture");
			JsonReader.NativeFieldInfoPtr__dateTimeZoneHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_dateTimeZoneHandling");
			JsonReader.NativeFieldInfoPtr__maxDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_maxDepth");
			JsonReader.NativeFieldInfoPtr__hasExceededMaxDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_hasExceededMaxDepth");
			JsonReader.NativeFieldInfoPtr__dateParseHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_dateParseHandling");
			JsonReader.NativeFieldInfoPtr__floatParseHandling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_floatParseHandling");
			JsonReader.NativeFieldInfoPtr__dateFormatString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_dateFormatString");
			JsonReader.NativeFieldInfoPtr__stack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "_stack");
			JsonReader.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "<CloseInput>k__BackingField");
			JsonReader.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, "<SupportMultipleContent>k__BackingField");
			JsonReader.NativeMethodInfoPtr_get_CurrentState_Protected_get_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663390);
			JsonReader.NativeMethodInfoPtr_get_CloseInput_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663391);
			JsonReader.NativeMethodInfoPtr_set_CloseInput_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663392);
			JsonReader.NativeMethodInfoPtr_get_SupportMultipleContent_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663393);
			JsonReader.NativeMethodInfoPtr_set_SupportMultipleContent_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663394);
			JsonReader.NativeMethodInfoPtr_get_DateTimeZoneHandling_Public_get_DateTimeZoneHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663395);
			JsonReader.NativeMethodInfoPtr_set_DateTimeZoneHandling_Public_set_Void_DateTimeZoneHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663396);
			JsonReader.NativeMethodInfoPtr_get_DateParseHandling_Public_get_DateParseHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663397);
			JsonReader.NativeMethodInfoPtr_set_DateParseHandling_Public_set_Void_DateParseHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663398);
			JsonReader.NativeMethodInfoPtr_get_FloatParseHandling_Public_get_FloatParseHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663399);
			JsonReader.NativeMethodInfoPtr_set_FloatParseHandling_Public_set_Void_FloatParseHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663400);
			JsonReader.NativeMethodInfoPtr_get_DateFormatString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663401);
			JsonReader.NativeMethodInfoPtr_set_DateFormatString_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663402);
			JsonReader.NativeMethodInfoPtr_get_MaxDepth_Public_get_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663403);
			JsonReader.NativeMethodInfoPtr_set_MaxDepth_Public_set_Void_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663404);
			JsonReader.NativeMethodInfoPtr_get_TokenType_Public_Virtual_New_get_JsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663405);
			JsonReader.NativeMethodInfoPtr_get_Value_Public_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663406);
			JsonReader.NativeMethodInfoPtr_get_ValueType_Public_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663407);
			JsonReader.NativeMethodInfoPtr_get_Depth_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663408);
			JsonReader.NativeMethodInfoPtr_get_Path_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663409);
			JsonReader.NativeMethodInfoPtr_get_Culture_Public_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663410);
			JsonReader.NativeMethodInfoPtr_set_Culture_Public_set_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663411);
			JsonReader.NativeMethodInfoPtr_GetPosition_Internal_JsonPosition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663412);
			JsonReader.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663413);
			JsonReader.NativeMethodInfoPtr_Push_Private_Void_JsonContainerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663414);
			JsonReader.NativeMethodInfoPtr_Pop_Private_JsonContainerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663415);
			JsonReader.NativeMethodInfoPtr_Peek_Private_JsonContainerType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663416);
			JsonReader.NativeMethodInfoPtr_Read_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663417);
			JsonReader.NativeMethodInfoPtr_ReadAsInt32_Public_Virtual_New_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663418);
			JsonReader.NativeMethodInfoPtr_ReadInt32String_Internal_Nullable_1_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663419);
			JsonReader.NativeMethodInfoPtr_ReadAsString_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663420);
			JsonReader.NativeMethodInfoPtr_ReadAsBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663421);
			JsonReader.NativeMethodInfoPtr_ReadArrayIntoByteArray_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663422);
			JsonReader.NativeMethodInfoPtr_ReadArrayElementIntoByteArrayReportDone_Private_Boolean_List_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663423);
			JsonReader.NativeMethodInfoPtr_ReadAsDouble_Public_Virtual_New_Nullable_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663424);
			JsonReader.NativeMethodInfoPtr_ReadDoubleString_Internal_Nullable_1_Double_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663425);
			JsonReader.NativeMethodInfoPtr_ReadAsBoolean_Public_Virtual_New_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663426);
			JsonReader.NativeMethodInfoPtr_ReadBooleanString_Internal_Nullable_1_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663427);
			JsonReader.NativeMethodInfoPtr_ReadAsDecimal_Public_Virtual_New_Nullable_1_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663428);
			JsonReader.NativeMethodInfoPtr_ReadDecimalString_Internal_Nullable_1_Decimal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663429);
			JsonReader.NativeMethodInfoPtr_ReadAsDateTime_Public_Virtual_New_Nullable_1_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663430);
			JsonReader.NativeMethodInfoPtr_ReadDateTimeString_Internal_Nullable_1_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663431);
			JsonReader.NativeMethodInfoPtr_ReadAsDateTimeOffset_Public_Virtual_New_Nullable_1_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663432);
			JsonReader.NativeMethodInfoPtr_ReadDateTimeOffsetString_Internal_Nullable_1_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663433);
			JsonReader.NativeMethodInfoPtr_ReaderReadAndAssert_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663434);
			JsonReader.NativeMethodInfoPtr_CreateUnexpectedEndException_Internal_JsonReaderException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663435);
			JsonReader.NativeMethodInfoPtr_ReadIntoWrappedTypeObject_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663436);
			JsonReader.NativeMethodInfoPtr_Skip_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663437);
			JsonReader.NativeMethodInfoPtr_SetToken_Protected_Void_JsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663438);
			JsonReader.NativeMethodInfoPtr_SetToken_Protected_Void_JsonToken_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663439);
			JsonReader.NativeMethodInfoPtr_SetToken_Protected_Void_JsonToken_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663440);
			JsonReader.NativeMethodInfoPtr_SetPostValueState_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663441);
			JsonReader.NativeMethodInfoPtr_UpdateScopeWithFinishedValue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663442);
			JsonReader.NativeMethodInfoPtr_ValidateEnd_Private_Void_JsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663443);
			JsonReader.NativeMethodInfoPtr_SetStateBasedOnCurrent_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663444);
			JsonReader.NativeMethodInfoPtr_SetFinished_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663445);
			JsonReader.NativeMethodInfoPtr_GetTypeForCloseToken_Private_JsonContainerType_JsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663446);
			JsonReader.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663447);
			JsonReader.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663448);
			JsonReader.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663449);
			JsonReader.NativeMethodInfoPtr_ReadAndAssert_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663450);
			JsonReader.NativeMethodInfoPtr_ReadForTypeAndAssert_Internal_Void_JsonContract_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663451);
			JsonReader.NativeMethodInfoPtr_ReadForType_Internal_Boolean_JsonContract_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663452);
			JsonReader.NativeMethodInfoPtr_ReadAndMoveToContent_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663453);
			JsonReader.NativeMethodInfoPtr_MoveToContent_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663454);
			JsonReader.NativeMethodInfoPtr_GetContentToken_Private_JsonToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonReader>.NativeClassPtr, 100663455);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000145 RID: 325 RVA: 0x000083B0 File Offset: 0x000065B0
		// (set) Token: 0x06000146 RID: 326 RVA: 0x000083D8 File Offset: 0x000065D8
		public unsafe JsonToken _tokenType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__tokenType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__tokenType)) = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000083FC File Offset: 0x000065FC
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00008430 File Offset: 0x00006630
		public unsafe Object _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00008458 File Offset: 0x00006658
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00008480 File Offset: 0x00006680
		public unsafe char _quoteChar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__quoteChar);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__quoteChar)) = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000084A4 File Offset: 0x000066A4
		// (set) Token: 0x0600014C RID: 332 RVA: 0x000084CC File Offset: 0x000066CC
		public unsafe JsonReader.State _currentState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__currentState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__currentState)) = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000084F0 File Offset: 0x000066F0
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00008522 File Offset: 0x00006722
		public JsonPosition _currentPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__currentPosition);
				return new JsonPosition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__currentPosition), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<JsonPosition>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00008558 File Offset: 0x00006758
		// (set) Token: 0x06000150 RID: 336 RVA: 0x0000858C File Offset: 0x0000678C
		public unsafe CultureInfo _culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__culture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__culture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000085B4 File Offset: 0x000067B4
		// (set) Token: 0x06000152 RID: 338 RVA: 0x000085DC File Offset: 0x000067DC
		public unsafe DateTimeZoneHandling _dateTimeZoneHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__dateTimeZoneHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__dateTimeZoneHandling)) = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00008600 File Offset: 0x00006800
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00008634 File Offset: 0x00006834
		public unsafe Nullable<int> _maxDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__maxDepth);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__maxDepth), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000865C File Offset: 0x0000685C
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00008684 File Offset: 0x00006884
		public unsafe bool _hasExceededMaxDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__hasExceededMaxDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__hasExceededMaxDepth)) = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000086A8 File Offset: 0x000068A8
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000086D0 File Offset: 0x000068D0
		public unsafe DateParseHandling _dateParseHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__dateParseHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__dateParseHandling)) = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000086F4 File Offset: 0x000068F4
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000871C File Offset: 0x0000691C
		public unsafe FloatParseHandling _floatParseHandling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__floatParseHandling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__floatParseHandling)) = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00008740 File Offset: 0x00006940
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00008769 File Offset: 0x00006969
		public unsafe string _dateFormatString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__dateFormatString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__dateFormatString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00008790 File Offset: 0x00006990
		// (set) Token: 0x0600015E RID: 350 RVA: 0x000087C4 File Offset: 0x000069C4
		public unsafe List<JsonPosition> _stack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__stack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<JsonPosition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr__stack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600015F RID: 351 RVA: 0x000087EC File Offset: 0x000069EC
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00008814 File Offset: 0x00006A14
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00008838 File Offset: 0x00006A38
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00008860 File Offset: 0x00006A60
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonReader.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeFieldInfoPtr__tokenType;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeFieldInfoPtr__quoteChar;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr__currentState;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeFieldInfoPtr__currentPosition;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeFieldInfoPtr__culture;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeFieldInfoPtr__dateTimeZoneHandling;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeFieldInfoPtr__maxDepth;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeFieldInfoPtr__hasExceededMaxDepth;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeFieldInfoPtr__dateParseHandling;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeFieldInfoPtr__floatParseHandling;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeFieldInfoPtr__dateFormatString;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeFieldInfoPtr__stack;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentState_Protected_get_State_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_get_CloseInput_Public_get_Boolean_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_set_CloseInput_Public_set_Void_Boolean_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_get_SupportMultipleContent_Public_get_Boolean_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_set_SupportMultipleContent_Public_set_Void_Boolean_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_get_DateTimeZoneHandling_Public_get_DateTimeZoneHandling_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_set_DateTimeZoneHandling_Public_set_Void_DateTimeZoneHandling_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_get_DateParseHandling_Public_get_DateParseHandling_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr_set_DateParseHandling_Public_set_Void_DateParseHandling_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_get_FloatParseHandling_Public_get_FloatParseHandling_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_set_FloatParseHandling_Public_set_Void_FloatParseHandling_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_get_DateFormatString_Public_get_String_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr_set_DateFormatString_Public_set_Void_String_0;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxDepth_Public_get_Nullable_1_Int32_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxDepth_Public_set_Void_Nullable_1_Int32_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_get_TokenType_Public_Virtual_New_get_JsonToken_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Virtual_New_get_Object_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueType_Public_Virtual_New_get_Type_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_get_Depth_Public_Virtual_New_get_Int32_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_get_Path_Public_Virtual_New_get_String_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_get_Culture_Public_get_CultureInfo_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_set_Culture_Public_set_Void_CultureInfo_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_GetPosition_Internal_JsonPosition_Int32_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_Push_Private_Void_JsonContainerType_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_Pop_Private_JsonContainerType_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_Peek_Private_JsonContainerType_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsInt32_Public_Virtual_New_Nullable_1_Int32_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_ReadInt32String_Internal_Nullable_1_Int32_String_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsString_Public_Virtual_New_String_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsBytes_Public_Virtual_New_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_ReadArrayIntoByteArray_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_ReadArrayElementIntoByteArrayReportDone_Private_Boolean_List_1_Byte_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsDouble_Public_Virtual_New_Nullable_1_Double_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_ReadDoubleString_Internal_Nullable_1_Double_String_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsBoolean_Public_Virtual_New_Nullable_1_Boolean_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_ReadBooleanString_Internal_Nullable_1_Boolean_String_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsDecimal_Public_Virtual_New_Nullable_1_Decimal_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_ReadDecimalString_Internal_Nullable_1_Decimal_String_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsDateTime_Public_Virtual_New_Nullable_1_DateTime_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_ReadDateTimeString_Internal_Nullable_1_DateTime_String_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_ReadAsDateTimeOffset_Public_Virtual_New_Nullable_1_DateTimeOffset_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_ReadDateTimeOffsetString_Internal_Nullable_1_DateTimeOffset_String_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_ReaderReadAndAssert_Internal_Void_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnexpectedEndException_Internal_JsonReaderException_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_ReadIntoWrappedTypeObject_Internal_Void_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_Skip_Public_Void_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_SetToken_Protected_Void_JsonToken_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_SetToken_Protected_Void_JsonToken_Object_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_SetToken_Protected_Void_JsonToken_Object_Boolean_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_SetPostValueState_Internal_Void_Boolean_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_UpdateScopeWithFinishedValue_Private_Void_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_ValidateEnd_Private_Void_JsonToken_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_SetStateBasedOnCurrent_Protected_Void_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_SetFinished_Private_Void_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeForCloseToken_Private_JsonContainerType_JsonToken_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_ReadAndAssert_Internal_Void_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_ReadForTypeAndAssert_Internal_Void_JsonContract_Boolean_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_ReadForType_Internal_Boolean_JsonContract_Boolean_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_ReadAndMoveToContent_Internal_Boolean_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_MoveToContent_Internal_Boolean_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_GetContentToken_Private_JsonToken_0;

		// Token: 0x02000027 RID: 39
		public enum State
		{
			// Token: 0x0400010A RID: 266
			Start,
			// Token: 0x0400010B RID: 267
			Complete,
			// Token: 0x0400010C RID: 268
			Property,
			// Token: 0x0400010D RID: 269
			ObjectStart,
			// Token: 0x0400010E RID: 270
			Object,
			// Token: 0x0400010F RID: 271
			ArrayStart,
			// Token: 0x04000110 RID: 272
			Array,
			// Token: 0x04000111 RID: 273
			Closed,
			// Token: 0x04000112 RID: 274
			PostValue,
			// Token: 0x04000113 RID: 275
			ConstructorStart,
			// Token: 0x04000114 RID: 276
			Constructor,
			// Token: 0x04000115 RID: 277
			Error,
			// Token: 0x04000116 RID: 278
			Finished
		}
	}
}
