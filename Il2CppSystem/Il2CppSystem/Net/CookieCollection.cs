using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Net
{
	// Token: 0x020001CC RID: 460
	[Serializable]
	public class CookieCollection : Object
	{
		// Token: 0x06001A5D RID: 6749 RVA: 0x00086D94 File Offset: 0x00084F94
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 594490, RefRangeEnd = 594493, XrefRangeStart = 594480, XrefRangeEnd = 594490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CookieCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170007FD RID: 2045
		public unsafe Cookie this[int index]
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 594495, RefRangeEnd = 594498, XrefRangeStart = 594493, XrefRangeEnd = 594495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_get_Item_Public_get_Cookie_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Cookie>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x00086E48 File Offset: 0x00085048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594498, XrefRangeEnd = 594507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(Cookie cookie)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cookie);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_Add_Public_Void_Cookie_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x00086EA4 File Offset: 0x000850A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594530, RefRangeEnd = 594531, XrefRangeStart = 594507, XrefRangeEnd = 594530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(CookieCollection cookies)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cookies);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_Add_Public_Void_CookieCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x00086F00 File Offset: 0x00085100
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594531, XrefRangeEnd = 594532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001A62 RID: 6754 RVA: 0x00086F50 File Offset: 0x00085150
		public unsafe virtual bool IsSynchronized
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06001A63 RID: 6755 RVA: 0x00086FA0 File Offset: 0x000851A0
		public unsafe virtual Object SyncRoot
		{
			[CallerCount(941)]
			[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x00086FF8 File Offset: 0x000851F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594532, XrefRangeEnd = 594533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CopyTo(Array array, int index)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00087064 File Offset: 0x00085264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594533, XrefRangeEnd = 594537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime TimeStamp(CookieCollection.Stamp how)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref how;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_TimeStamp_Internal_DateTime_Stamp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06001A66 RID: 6758 RVA: 0x000870C8 File Offset: 0x000852C8
		public unsafe bool IsOtherVersionSeen
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_get_IsOtherVersionSeen_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x00087118 File Offset: 0x00085318
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 594570, RefRangeEnd = 594573, XrefRangeStart = 594537, XrefRangeEnd = 594570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InternalAdd(Cookie cookie, bool isStrict)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cookie);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isStrict;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_InternalAdd_Internal_Int32_Cookie_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x00087194 File Offset: 0x00085394
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 594595, RefRangeEnd = 594598, XrefRangeStart = 594573, XrefRangeEnd = 594595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(Cookie cookie)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cookie);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_IndexOf_Internal_Int32_Cookie_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x000871FC File Offset: 0x000853FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594598, XrefRangeEnd = 594599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAt(int idx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref idx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_RemoveAt_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x00087250 File Offset: 0x00085450
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 594604, RefRangeEnd = 594605, XrefRangeStart = 594599, XrefRangeEnd = 594604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x000872A8 File Offset: 0x000854A8
		// Note: this type is marked as 'beforefieldinit'.
		static CookieCollection()
		{
			Il2CppClassPointerStore<CookieCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "CookieCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr);
			CookieCollection.NativeFieldInfoPtr_m_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, "m_version");
			CookieCollection.NativeFieldInfoPtr_m_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, "m_list");
			CookieCollection.NativeFieldInfoPtr_m_TimeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, "m_TimeStamp");
			CookieCollection.NativeFieldInfoPtr_m_has_other_versions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, "m_has_other_versions");
			CookieCollection.NativeFieldInfoPtr_m_IsReadOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, "m_IsReadOnly");
			CookieCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666670);
			CookieCollection.NativeMethodInfoPtr_get_Item_Public_get_Cookie_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666671);
			CookieCollection.NativeMethodInfoPtr_Add_Public_Void_Cookie_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666672);
			CookieCollection.NativeMethodInfoPtr_Add_Public_Void_CookieCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666673);
			CookieCollection.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666674);
			CookieCollection.NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666675);
			CookieCollection.NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666676);
			CookieCollection.NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666677);
			CookieCollection.NativeMethodInfoPtr_TimeStamp_Internal_DateTime_Stamp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666678);
			CookieCollection.NativeMethodInfoPtr_get_IsOtherVersionSeen_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666679);
			CookieCollection.NativeMethodInfoPtr_InternalAdd_Internal_Int32_Cookie_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666680);
			CookieCollection.NativeMethodInfoPtr_IndexOf_Internal_Int32_Cookie_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666681);
			CookieCollection.NativeMethodInfoPtr_RemoveAt_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666682);
			CookieCollection.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, 100666683);
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x0000257C File Offset: 0x0000077C
		public CookieCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x00087454 File Offset: 0x00085654
		// (set) Token: 0x06001A6E RID: 6766 RVA: 0x0008747C File Offset: 0x0008567C
		public unsafe int m_version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_version)) = value;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x000874A0 File Offset: 0x000856A0
		// (set) Token: 0x06001A70 RID: 6768 RVA: 0x000874D4 File Offset: 0x000856D4
		public unsafe ArrayList m_list
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_list);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ArrayList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_list), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x000874FC File Offset: 0x000856FC
		// (set) Token: 0x06001A72 RID: 6770 RVA: 0x00087524 File Offset: 0x00085724
		public unsafe DateTime m_TimeStamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_TimeStamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_TimeStamp)) = value;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x00087548 File Offset: 0x00085748
		// (set) Token: 0x06001A74 RID: 6772 RVA: 0x00087570 File Offset: 0x00085770
		public unsafe bool m_has_other_versions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_has_other_versions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_has_other_versions)) = value;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x00087594 File Offset: 0x00085794
		// (set) Token: 0x06001A76 RID: 6774 RVA: 0x000875BC File Offset: 0x000857BC
		public unsafe bool m_IsReadOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_IsReadOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.NativeFieldInfoPtr_m_IsReadOnly)) = value;
			}
		}

		// Token: 0x040015C8 RID: 5576
		private static readonly IntPtr NativeFieldInfoPtr_m_version;

		// Token: 0x040015C9 RID: 5577
		private static readonly IntPtr NativeFieldInfoPtr_m_list;

		// Token: 0x040015CA RID: 5578
		private static readonly IntPtr NativeFieldInfoPtr_m_TimeStamp;

		// Token: 0x040015CB RID: 5579
		private static readonly IntPtr NativeFieldInfoPtr_m_has_other_versions;

		// Token: 0x040015CC RID: 5580
		private static readonly IntPtr NativeFieldInfoPtr_m_IsReadOnly;

		// Token: 0x040015CD RID: 5581
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040015CE RID: 5582
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Cookie_Int32_0;

		// Token: 0x040015CF RID: 5583
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_Cookie_0;

		// Token: 0x040015D0 RID: 5584
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_CookieCollection_0;

		// Token: 0x040015D1 RID: 5585
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040015D2 RID: 5586
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSynchronized_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040015D3 RID: 5587
		private static readonly IntPtr NativeMethodInfoPtr_get_SyncRoot_Public_Virtual_Final_New_get_Object_0;

		// Token: 0x040015D4 RID: 5588
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Virtual_Final_New_Void_Array_Int32_0;

		// Token: 0x040015D5 RID: 5589
		private static readonly IntPtr NativeMethodInfoPtr_TimeStamp_Internal_DateTime_Stamp_0;

		// Token: 0x040015D6 RID: 5590
		private static readonly IntPtr NativeMethodInfoPtr_get_IsOtherVersionSeen_Internal_get_Boolean_0;

		// Token: 0x040015D7 RID: 5591
		private static readonly IntPtr NativeMethodInfoPtr_InternalAdd_Internal_Int32_Cookie_Boolean_0;

		// Token: 0x040015D8 RID: 5592
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Internal_Int32_Cookie_0;

		// Token: 0x040015D9 RID: 5593
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAt_Internal_Void_Int32_0;

		// Token: 0x040015DA RID: 5594
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x020001CD RID: 461
		public enum Stamp
		{
			// Token: 0x040015DC RID: 5596
			Check,
			// Token: 0x040015DD RID: 5597
			Set,
			// Token: 0x040015DE RID: 5598
			SetToUnused,
			// Token: 0x040015DF RID: 5599
			SetToMaxUsed
		}

		// Token: 0x020001CE RID: 462
		public class CookieCollectionEnumerator : Object
		{
			// Token: 0x06001A77 RID: 6775 RVA: 0x000875E0 File Offset: 0x000857E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594460, XrefRangeEnd = 594462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CookieCollectionEnumerator(CookieCollection cookies)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cookies);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.CookieCollectionEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_CookieCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000806 RID: 2054
			// (get) Token: 0x06001A78 RID: 6776 RVA: 0x00087644 File Offset: 0x00085844
			public unsafe virtual Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 594462, XrefRangeEnd = 594480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.CookieCollectionEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001A79 RID: 6777 RVA: 0x0008769C File Offset: 0x0008589C
			[CallerCount(0)]
			public unsafe virtual bool System_Collections_IEnumerator_MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.CookieCollectionEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001A7A RID: 6778 RVA: 0x000876EC File Offset: 0x000858EC
			[CallerCount(0)]
			public unsafe virtual void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CookieCollection.CookieCollectionEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001A7B RID: 6779 RVA: 0x00087730 File Offset: 0x00085930
			// Note: this type is marked as 'beforefieldinit'.
			static CookieCollectionEnumerator()
			{
				Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CookieCollection>.NativeClassPtr, "CookieCollectionEnumerator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr);
				CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_cookies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr, "m_cookies");
				CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr, "m_count");
				CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr, "m_index");
				CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr, "m_version");
				CookieCollection.CookieCollectionEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_CookieCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr, 100666684);
				CookieCollection.CookieCollectionEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr, 100666685);
				CookieCollection.CookieCollectionEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr, 100666686);
				CookieCollection.CookieCollectionEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CookieCollection.CookieCollectionEnumerator>.NativeClassPtr, 100666687);
			}

			// Token: 0x06001A7C RID: 6780 RVA: 0x0000257C File Offset: 0x0000077C
			public CookieCollectionEnumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000802 RID: 2050
			// (get) Token: 0x06001A7D RID: 6781 RVA: 0x000877FC File Offset: 0x000859FC
			// (set) Token: 0x06001A7E RID: 6782 RVA: 0x00087830 File Offset: 0x00085A30
			public unsafe CookieCollection m_cookies
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_cookies);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CookieCollection>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_cookies), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000803 RID: 2051
			// (get) Token: 0x06001A7F RID: 6783 RVA: 0x00087858 File Offset: 0x00085A58
			// (set) Token: 0x06001A80 RID: 6784 RVA: 0x00087880 File Offset: 0x00085A80
			public unsafe int m_count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_count)) = value;
				}
			}

			// Token: 0x17000804 RID: 2052
			// (get) Token: 0x06001A81 RID: 6785 RVA: 0x000878A4 File Offset: 0x00085AA4
			// (set) Token: 0x06001A82 RID: 6786 RVA: 0x000878CC File Offset: 0x00085ACC
			public unsafe int m_index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_index)) = value;
				}
			}

			// Token: 0x17000805 RID: 2053
			// (get) Token: 0x06001A83 RID: 6787 RVA: 0x000878F0 File Offset: 0x00085AF0
			// (set) Token: 0x06001A84 RID: 6788 RVA: 0x00087918 File Offset: 0x00085B18
			public unsafe int m_version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CookieCollection.CookieCollectionEnumerator.NativeFieldInfoPtr_m_version)) = value;
				}
			}

			// Token: 0x040015E0 RID: 5600
			private static readonly IntPtr NativeFieldInfoPtr_m_cookies;

			// Token: 0x040015E1 RID: 5601
			private static readonly IntPtr NativeFieldInfoPtr_m_count;

			// Token: 0x040015E2 RID: 5602
			private static readonly IntPtr NativeFieldInfoPtr_m_index;

			// Token: 0x040015E3 RID: 5603
			private static readonly IntPtr NativeFieldInfoPtr_m_version;

			// Token: 0x040015E4 RID: 5604
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CookieCollection_0;

			// Token: 0x040015E5 RID: 5605
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040015E6 RID: 5606
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040015E7 RID: 5607
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;
		}
	}
}
