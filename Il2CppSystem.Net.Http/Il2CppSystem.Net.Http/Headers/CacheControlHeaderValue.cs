using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x0200001E RID: 30
	public class CacheControlHeaderValue : Object
	{
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000A6B8 File Offset: 0x000088B8
		public unsafe ICollection<NameValueHeaderValue> Extensions
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128788, XrefRangeEnd = 1128795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_Extensions_Public_get_ICollection_1_NameValueHeaderValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<NameValueHeaderValue>>(intPtr3) : null;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000A710 File Offset: 0x00008910
		// (set) Token: 0x060001DF RID: 479 RVA: 0x0000A75C File Offset: 0x0000895C
		public unsafe Nullable<TimeSpan> MaxAge
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_MaxAge_Public_get_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 722833, RefRangeEnd = 722838, XrefRangeStart = 722833, XrefRangeEnd = 722838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_MaxAge_Public_set_Void_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000A7BC File Offset: 0x000089BC
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000A80C File Offset: 0x00008A0C
		public unsafe bool MaxStale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_MaxStale_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_MaxStale_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000A860 File Offset: 0x00008A60
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000A8AC File Offset: 0x00008AAC
		public unsafe Nullable<TimeSpan> MaxStaleLimit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_MaxStaleLimit_Public_get_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_MaxStaleLimit_Public_set_Void_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000A90C File Offset: 0x00008B0C
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x0000A958 File Offset: 0x00008B58
		public unsafe Nullable<TimeSpan> MinFresh
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_MinFresh_Public_get_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_MinFresh_Public_set_Void_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000A9B8 File Offset: 0x00008BB8
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000AA08 File Offset: 0x00008C08
		public unsafe bool MustRevalidate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_MustRevalidate_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_MustRevalidate_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000AA5C File Offset: 0x00008C5C
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000AAAC File Offset: 0x00008CAC
		public unsafe bool NoCache
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_NoCache_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_NoCache_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000AB00 File Offset: 0x00008D00
		public unsafe ICollection<string> NoCacheHeaders
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1128802, RefRangeEnd = 1128803, XrefRangeStart = 1128795, XrefRangeEnd = 1128802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_NoCacheHeaders_Public_get_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060001EB RID: 491 RVA: 0x0000AB58 File Offset: 0x00008D58
		// (set) Token: 0x060001EC RID: 492 RVA: 0x0000ABA8 File Offset: 0x00008DA8
		public unsafe bool NoStore
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_NoStore_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_NoStore_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060001ED RID: 493 RVA: 0x0000ABFC File Offset: 0x00008DFC
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000AC4C File Offset: 0x00008E4C
		public unsafe bool NoTransform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_NoTransform_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_NoTransform_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000ACA0 File Offset: 0x00008EA0
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000ACF0 File Offset: 0x00008EF0
		public unsafe bool OnlyIfCached
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_OnlyIfCached_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_OnlyIfCached_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000AD44 File Offset: 0x00008F44
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000AD94 File Offset: 0x00008F94
		public unsafe bool Private
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_Private_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_Private_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000ADE8 File Offset: 0x00008FE8
		public unsafe ICollection<string> PrivateHeaders
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1128810, RefRangeEnd = 1128811, XrefRangeStart = 1128803, XrefRangeEnd = 1128810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_PrivateHeaders_Public_get_ICollection_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr3) : null;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000AE40 File Offset: 0x00009040
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000AE90 File Offset: 0x00009090
		public unsafe bool ProxyRevalidate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_ProxyRevalidate_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_ProxyRevalidate_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000AEE4 File Offset: 0x000090E4
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000AF34 File Offset: 0x00009134
		public unsafe bool Public
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_Public_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_Public_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000AF88 File Offset: 0x00009188
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000AFD4 File Offset: 0x000091D4
		public unsafe Nullable<TimeSpan> SharedMaxAge
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_get_SharedMaxAge_Public_get_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<TimeSpan>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_set_SharedMaxAge_Public_set_Void_Nullable_1_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000B034 File Offset: 0x00009234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128811, XrefRangeEnd = 1128880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object System_ICloneable_Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000B08C File Offset: 0x0000928C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128880, XrefRangeEnd = 1128905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CacheControlHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000B100 File Offset: 0x00009300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128905, XrefRangeEnd = 1128934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CacheControlHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000B15C File Offset: 0x0000935C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1128934, XrefRangeEnd = 1129077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string input, out CacheControlHeaderValue parsedValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_CacheControlHeaderValue_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			parsedValue = ((intPtr4 == 0) ? null : new CacheControlHeaderValue(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000B1E4 File Offset: 0x000093E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129077, XrefRangeEnd = 1129214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CacheControlHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000B23C File Offset: 0x0000943C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CacheControlHeaderValue()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CacheControlHeaderValue.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000B288 File Offset: 0x00009488
		// Note: this type is marked as 'beforefieldinit'.
		static CacheControlHeaderValue()
		{
			Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "CacheControlHeaderValue");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr);
			CacheControlHeaderValue.NativeFieldInfoPtr_extensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "extensions");
			CacheControlHeaderValue.NativeFieldInfoPtr_no_cache_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "no_cache_headers");
			CacheControlHeaderValue.NativeFieldInfoPtr_private_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "private_headers");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<MaxAge>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<MaxStale>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<MaxStaleLimit>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<MinFresh>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<MustRevalidate>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<NoCache>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<NoStore>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<NoTransform>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<OnlyIfCached>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<Private>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<ProxyRevalidate>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<Public>k__BackingField");
			CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, "<SharedMaxAge>k__BackingField");
			CacheControlHeaderValue.NativeMethodInfoPtr_get_Extensions_Public_get_ICollection_1_NameValueHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663466);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_MaxAge_Public_get_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663467);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_MaxAge_Public_set_Void_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663468);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_MaxStale_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663469);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_MaxStale_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663470);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_MaxStaleLimit_Public_get_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663471);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_MaxStaleLimit_Public_set_Void_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663472);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_MinFresh_Public_get_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663473);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_MinFresh_Public_set_Void_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663474);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_MustRevalidate_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663475);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_MustRevalidate_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663476);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_NoCache_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663477);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_NoCache_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663478);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_NoCacheHeaders_Public_get_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663479);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_NoStore_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663480);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_NoStore_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663481);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_NoTransform_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663482);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_NoTransform_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663483);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_OnlyIfCached_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663484);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_OnlyIfCached_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663485);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_Private_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663486);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_Private_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663487);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_PrivateHeaders_Public_get_ICollection_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663488);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_ProxyRevalidate_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663489);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_ProxyRevalidate_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663490);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_Public_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663491);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_Public_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663492);
			CacheControlHeaderValue.NativeMethodInfoPtr_get_SharedMaxAge_Public_get_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663493);
			CacheControlHeaderValue.NativeMethodInfoPtr_set_SharedMaxAge_Public_set_Void_Nullable_1_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663494);
			CacheControlHeaderValue.NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663495);
			CacheControlHeaderValue.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663496);
			CacheControlHeaderValue.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663497);
			CacheControlHeaderValue.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_CacheControlHeaderValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663498);
			CacheControlHeaderValue.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663499);
			CacheControlHeaderValue.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CacheControlHeaderValue>.NativeClassPtr, 100663500);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00002823 File Offset: 0x00000A23
		public CacheControlHeaderValue(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000B6B4 File Offset: 0x000098B4
		// (set) Token: 0x06000203 RID: 515 RVA: 0x0000B6E8 File Offset: 0x000098E8
		public unsafe List<NameValueHeaderValue> extensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_extensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<NameValueHeaderValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_extensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000B710 File Offset: 0x00009910
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000B744 File Offset: 0x00009944
		public unsafe List<string> no_cache_headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_no_cache_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_no_cache_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000B76C File Offset: 0x0000996C
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000B7A0 File Offset: 0x000099A0
		public unsafe List<string> private_headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_private_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_private_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000B7C8 File Offset: 0x000099C8
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000B7FA File Offset: 0x000099FA
		public Nullable<TimeSpan> field_Private_Nullable_1_TimeSpan_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0);
				return new Nullable<TimeSpan>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000B830 File Offset: 0x00009A30
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000B858 File Offset: 0x00009A58
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000B87C File Offset: 0x00009A7C
		// (set) Token: 0x0600020D RID: 525 RVA: 0x0000B8AE File Offset: 0x00009AAE
		public Nullable<TimeSpan> field_Private_Nullable_1_TimeSpan_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_1);
				return new Nullable<TimeSpan>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000B8E4 File Offset: 0x00009AE4
		// (set) Token: 0x0600020F RID: 527 RVA: 0x0000B916 File Offset: 0x00009B16
		public Nullable<TimeSpan> field_Private_Nullable_1_TimeSpan_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_2);
				return new Nullable<TimeSpan>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000B94C File Offset: 0x00009B4C
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000B974 File Offset: 0x00009B74
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000B998 File Offset: 0x00009B98
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000B9C0 File Offset: 0x00009BC0
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000B9E4 File Offset: 0x00009BE4
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000BA0C File Offset: 0x00009C0C
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000BA30 File Offset: 0x00009C30
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000BA58 File Offset: 0x00009C58
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000BA7C File Offset: 0x00009C7C
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000BAA4 File Offset: 0x00009CA4
		public unsafe bool field_Private_Boolean_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000BAC8 File Offset: 0x00009CC8
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0000BAF0 File Offset: 0x00009CF0
		public unsafe bool field_Private_Boolean_6
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_6);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_6)) = value;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000BB14 File Offset: 0x00009D14
		// (set) Token: 0x0600021D RID: 541 RVA: 0x0000BB3C File Offset: 0x00009D3C
		public unsafe bool field_Private_Boolean_7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_7);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_7)) = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600021E RID: 542 RVA: 0x0000BB60 File Offset: 0x00009D60
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0000BB88 File Offset: 0x00009D88
		public unsafe bool field_Private_Boolean_8
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_8);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Boolean_8)) = value;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000BBAC File Offset: 0x00009DAC
		// (set) Token: 0x06000221 RID: 545 RVA: 0x0000BBDE File Offset: 0x00009DDE
		public Nullable<TimeSpan> field_Private_Nullable_1_TimeSpan_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_3);
				return new Nullable<TimeSpan>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CacheControlHeaderValue.NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_3), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<TimeSpan>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeFieldInfoPtr_extensions;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeFieldInfoPtr_no_cache_headers;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeFieldInfoPtr_private_headers;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_1;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_2;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_6;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_7;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_8;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_TimeSpan_3;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_get_Extensions_Public_get_ICollection_1_NameValueHeaderValue_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxAge_Public_get_Nullable_1_TimeSpan_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxAge_Public_set_Void_Nullable_1_TimeSpan_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxStale_Public_get_Boolean_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxStale_Public_set_Void_Boolean_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxStaleLimit_Public_get_Nullable_1_TimeSpan_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxStaleLimit_Public_set_Void_Nullable_1_TimeSpan_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr_get_MinFresh_Public_get_Nullable_1_TimeSpan_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_set_MinFresh_Public_set_Void_Nullable_1_TimeSpan_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_get_MustRevalidate_Public_get_Boolean_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_set_MustRevalidate_Public_set_Void_Boolean_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_get_NoCache_Public_get_Boolean_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_set_NoCache_Public_set_Void_Boolean_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_get_NoCacheHeaders_Public_get_ICollection_1_String_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_get_NoStore_Public_get_Boolean_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_set_NoStore_Public_set_Void_Boolean_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_get_NoTransform_Public_get_Boolean_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_set_NoTransform_Public_set_Void_Boolean_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_get_OnlyIfCached_Public_get_Boolean_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_set_OnlyIfCached_Public_set_Void_Boolean_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_get_Private_Public_get_Boolean_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_set_Private_Public_set_Void_Boolean_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_get_PrivateHeaders_Public_get_ICollection_1_String_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_get_ProxyRevalidate_Public_get_Boolean_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr_set_ProxyRevalidate_Public_set_Void_Boolean_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr_get_Public_Public_get_Boolean_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr_set_Public_Public_set_Void_Boolean_0;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr_get_SharedMaxAge_Public_get_Nullable_1_TimeSpan_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_set_SharedMaxAge_Public_set_Void_Nullable_1_TimeSpan_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_System_ICloneable_Clone_Private_Virtual_Final_New_Object_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_byref_CacheControlHeaderValue_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
