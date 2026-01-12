using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020000B5 RID: 181
	public class UriBuilder : Object
	{
		// Token: 0x0600072B RID: 1835 RVA: 0x00025F5C File Offset: 0x0002415C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567350, RefRangeEnd = 567352, XrefRangeStart = 567315, XrefRangeEnd = 567350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UriBuilder(Uri uri)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriBuilder.NativeMethodInfoPtr__ctor_Public_Void_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x00025FC0 File Offset: 0x000241C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 567382, RefRangeEnd = 567383, XrefRangeStart = 567352, XrefRangeEnd = 567382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(Uri uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriBuilder.NativeMethodInfoPtr_Init_Private_Void_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x0002601C File Offset: 0x0002421C
		public unsafe string Path
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 567391, RefRangeEnd = 567392, XrefRangeStart = 567383, XrefRangeEnd = 567391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriBuilder.NativeMethodInfoPtr_set_Path_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (set) Token: 0x0600072E RID: 1838 RVA: 0x00026078 File Offset: 0x00024278
		public unsafe int Port
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 567392, RefRangeEnd = 567393, XrefRangeStart = 567392, XrefRangeEnd = 567392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriBuilder.NativeMethodInfoPtr_set_Port_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C8 RID: 456
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x000260CC File Offset: 0x000242CC
		public unsafe string Scheme
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 567403, RefRangeEnd = 567404, XrefRangeStart = 567393, XrefRangeEnd = 567403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriBuilder.NativeMethodInfoPtr_set_Scheme_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00026128 File Offset: 0x00024328
		public unsafe Uri Uri
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 567410, RefRangeEnd = 567414, XrefRangeStart = 567404, XrefRangeEnd = 567410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriBuilder.NativeMethodInfoPtr_get_Uri_Public_get_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x00026180 File Offset: 0x00024380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567414, XrefRangeEnd = 567415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object rparam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rparam);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UriBuilder.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x000261F4 File Offset: 0x000243F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567415, XrefRangeEnd = 567417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UriBuilder.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x00026250 File Offset: 0x00024450
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 567440, RefRangeEnd = 567442, XrefRangeStart = 567417, XrefRangeEnd = 567440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFieldsFromUri(Uri uri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UriBuilder.NativeMethodInfoPtr_SetFieldsFromUri_Private_Void_Uri_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x000262AC File Offset: 0x000244AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 567442, XrefRangeEnd = 567541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UriBuilder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x00026304 File Offset: 0x00024504
		// Note: this type is marked as 'beforefieldinit'.
		static UriBuilder()
		{
			Il2CppClassPointerStore<UriBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "UriBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr);
			UriBuilder.NativeFieldInfoPtr__changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_changed");
			UriBuilder.NativeFieldInfoPtr__fragment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_fragment");
			UriBuilder.NativeFieldInfoPtr__host = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_host");
			UriBuilder.NativeFieldInfoPtr__password = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_password");
			UriBuilder.NativeFieldInfoPtr__path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_path");
			UriBuilder.NativeFieldInfoPtr__port = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_port");
			UriBuilder.NativeFieldInfoPtr__query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_query");
			UriBuilder.NativeFieldInfoPtr__scheme = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_scheme");
			UriBuilder.NativeFieldInfoPtr__schemeDelimiter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_schemeDelimiter");
			UriBuilder.NativeFieldInfoPtr__uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_uri");
			UriBuilder.NativeFieldInfoPtr__username = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, "_username");
			UriBuilder.NativeMethodInfoPtr__ctor_Public_Void_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664174);
			UriBuilder.NativeMethodInfoPtr_Init_Private_Void_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664175);
			UriBuilder.NativeMethodInfoPtr_set_Path_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664176);
			UriBuilder.NativeMethodInfoPtr_set_Port_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664177);
			UriBuilder.NativeMethodInfoPtr_set_Scheme_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664178);
			UriBuilder.NativeMethodInfoPtr_get_Uri_Public_get_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664179);
			UriBuilder.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664180);
			UriBuilder.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664181);
			UriBuilder.NativeMethodInfoPtr_SetFieldsFromUri_Private_Void_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664182);
			UriBuilder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UriBuilder>.NativeClassPtr, 100664183);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0000257C File Offset: 0x0000077C
		public UriBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x000264D8 File Offset: 0x000246D8
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x00026500 File Offset: 0x00024700
		public unsafe bool _changed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__changed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__changed)) = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x00026524 File Offset: 0x00024724
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x0002654D File Offset: 0x0002474D
		public unsafe string _fragment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__fragment);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__fragment), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x00026574 File Offset: 0x00024774
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x0002659D File Offset: 0x0002479D
		public unsafe string _host
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__host);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__host), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x000265C4 File Offset: 0x000247C4
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x000265ED File Offset: 0x000247ED
		public unsafe string _password
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__password);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__password), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00026614 File Offset: 0x00024814
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x0002663D File Offset: 0x0002483D
		public unsafe string _path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00026664 File Offset: 0x00024864
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x0002668C File Offset: 0x0002488C
		public unsafe int _port
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__port);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__port)) = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x000266B0 File Offset: 0x000248B0
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x000266D9 File Offset: 0x000248D9
		public unsafe string _query
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__query);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__query), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x00026700 File Offset: 0x00024900
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x00026729 File Offset: 0x00024929
		public unsafe string _scheme
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__scheme);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__scheme), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x00026750 File Offset: 0x00024950
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x00026779 File Offset: 0x00024979
		public unsafe string _schemeDelimiter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__schemeDelimiter);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__schemeDelimiter), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x000267A0 File Offset: 0x000249A0
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x000267D4 File Offset: 0x000249D4
		public unsafe Uri _uri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__uri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__uri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x000267FC File Offset: 0x000249FC
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x00026825 File Offset: 0x00024A25
		public unsafe string _username
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__username);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UriBuilder.NativeFieldInfoPtr__username), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000566 RID: 1382
		private static readonly IntPtr NativeFieldInfoPtr__changed;

		// Token: 0x04000567 RID: 1383
		private static readonly IntPtr NativeFieldInfoPtr__fragment;

		// Token: 0x04000568 RID: 1384
		private static readonly IntPtr NativeFieldInfoPtr__host;

		// Token: 0x04000569 RID: 1385
		private static readonly IntPtr NativeFieldInfoPtr__password;

		// Token: 0x0400056A RID: 1386
		private static readonly IntPtr NativeFieldInfoPtr__path;

		// Token: 0x0400056B RID: 1387
		private static readonly IntPtr NativeFieldInfoPtr__port;

		// Token: 0x0400056C RID: 1388
		private static readonly IntPtr NativeFieldInfoPtr__query;

		// Token: 0x0400056D RID: 1389
		private static readonly IntPtr NativeFieldInfoPtr__scheme;

		// Token: 0x0400056E RID: 1390
		private static readonly IntPtr NativeFieldInfoPtr__schemeDelimiter;

		// Token: 0x0400056F RID: 1391
		private static readonly IntPtr NativeFieldInfoPtr__uri;

		// Token: 0x04000570 RID: 1392
		private static readonly IntPtr NativeFieldInfoPtr__username;

		// Token: 0x04000571 RID: 1393
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Uri_0;

		// Token: 0x04000572 RID: 1394
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_Uri_0;

		// Token: 0x04000573 RID: 1395
		private static readonly IntPtr NativeMethodInfoPtr_set_Path_Public_set_Void_String_0;

		// Token: 0x04000574 RID: 1396
		private static readonly IntPtr NativeMethodInfoPtr_set_Port_Public_set_Void_Int32_0;

		// Token: 0x04000575 RID: 1397
		private static readonly IntPtr NativeMethodInfoPtr_set_Scheme_Public_set_Void_String_0;

		// Token: 0x04000576 RID: 1398
		private static readonly IntPtr NativeMethodInfoPtr_get_Uri_Public_get_Uri_0;

		// Token: 0x04000577 RID: 1399
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000578 RID: 1400
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000579 RID: 1401
		private static readonly IntPtr NativeMethodInfoPtr_SetFieldsFromUri_Private_Void_Uri_0;

		// Token: 0x0400057A RID: 1402
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
