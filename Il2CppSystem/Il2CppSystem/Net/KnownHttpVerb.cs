using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Specialized;

namespace Il2CppSystem.Net
{
	// Token: 0x020001A0 RID: 416
	public class KnownHttpVerb : Object
	{
		// Token: 0x060017F6 RID: 6134 RVA: 0x0007B6C8 File Offset: 0x000798C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 592038, XrefRangeEnd = 592040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KnownHttpVerb(string name, bool requireContentBody, bool contentBodyNotAllowed, bool connectRequest, bool expectNoContentResponse)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requireContentBody;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contentBodyNotAllowed;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref connectRequest;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectNoContentResponse;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownHttpVerb.NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_Boolean_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x0007B778 File Offset: 0x00079978
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 592046, RefRangeEnd = 592048, XrefRangeStart = 592040, XrefRangeEnd = 592046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static KnownHttpVerb Parse(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KnownHttpVerb.NativeMethodInfoPtr_Parse_Public_Static_KnownHttpVerb_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<KnownHttpVerb>(intPtr3) : null;
			}
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x0007B7D8 File Offset: 0x000799D8
		// Note: this type is marked as 'beforefieldinit'.
		static KnownHttpVerb()
		{
			Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "KnownHttpVerb");
			KnownHttpVerb.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "Name");
			KnownHttpVerb.NativeFieldInfoPtr_RequireContentBody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "RequireContentBody");
			KnownHttpVerb.NativeFieldInfoPtr_ContentBodyNotAllowed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "ContentBodyNotAllowed");
			KnownHttpVerb.NativeFieldInfoPtr_ConnectRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "ConnectRequest");
			KnownHttpVerb.NativeFieldInfoPtr_ExpectNoContentResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "ExpectNoContentResponse");
			KnownHttpVerb.NativeFieldInfoPtr_NamedHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "NamedHeaders");
			KnownHttpVerb.NativeFieldInfoPtr_Get = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "Get");
			KnownHttpVerb.NativeFieldInfoPtr_Connect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "Connect");
			KnownHttpVerb.NativeFieldInfoPtr_Head = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "Head");
			KnownHttpVerb.NativeFieldInfoPtr_Put = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "Put");
			KnownHttpVerb.NativeFieldInfoPtr_Post = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "Post");
			KnownHttpVerb.NativeFieldInfoPtr_MkCol = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, "MkCol");
			KnownHttpVerb.NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, 100666387);
			KnownHttpVerb.NativeMethodInfoPtr_Parse_Public_Static_KnownHttpVerb_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KnownHttpVerb>.NativeClassPtr, 100666389);
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x0000257C File Offset: 0x0000077C
		public KnownHttpVerb(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x0007B918 File Offset: 0x00079B18
		// (set) Token: 0x060017FB RID: 6139 RVA: 0x0007B941 File Offset: 0x00079B41
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x0007B968 File Offset: 0x00079B68
		// (set) Token: 0x060017FD RID: 6141 RVA: 0x0007B990 File Offset: 0x00079B90
		public unsafe bool RequireContentBody
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_RequireContentBody);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_RequireContentBody)) = value;
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x0007B9B4 File Offset: 0x00079BB4
		// (set) Token: 0x060017FF RID: 6143 RVA: 0x0007B9DC File Offset: 0x00079BDC
		public unsafe bool ContentBodyNotAllowed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_ContentBodyNotAllowed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_ContentBodyNotAllowed)) = value;
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0007BA00 File Offset: 0x00079C00
		// (set) Token: 0x06001801 RID: 6145 RVA: 0x0007BA28 File Offset: 0x00079C28
		public unsafe bool ConnectRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_ConnectRequest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_ConnectRequest)) = value;
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x0007BA4C File Offset: 0x00079C4C
		// (set) Token: 0x06001803 RID: 6147 RVA: 0x0007BA74 File Offset: 0x00079C74
		public unsafe bool ExpectNoContentResponse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_ExpectNoContentResponse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KnownHttpVerb.NativeFieldInfoPtr_ExpectNoContentResponse)) = value;
			}
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x0007BA98 File Offset: 0x00079C98
		// (set) Token: 0x06001805 RID: 6149 RVA: 0x0007BAC3 File Offset: 0x00079CC3
		public unsafe static ListDictionary NamedHeaders
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KnownHttpVerb.NativeFieldInfoPtr_NamedHeaders, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListDictionary>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KnownHttpVerb.NativeFieldInfoPtr_NamedHeaders, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0007BAD8 File Offset: 0x00079CD8
		// (set) Token: 0x06001807 RID: 6151 RVA: 0x0007BB03 File Offset: 0x00079D03
		public unsafe static KnownHttpVerb Get
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KnownHttpVerb.NativeFieldInfoPtr_Get, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KnownHttpVerb>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KnownHttpVerb.NativeFieldInfoPtr_Get, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0007BB18 File Offset: 0x00079D18
		// (set) Token: 0x06001809 RID: 6153 RVA: 0x0007BB43 File Offset: 0x00079D43
		public unsafe static KnownHttpVerb Connect
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KnownHttpVerb.NativeFieldInfoPtr_Connect, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KnownHttpVerb>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KnownHttpVerb.NativeFieldInfoPtr_Connect, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x0007BB58 File Offset: 0x00079D58
		// (set) Token: 0x0600180B RID: 6155 RVA: 0x0007BB83 File Offset: 0x00079D83
		public unsafe static KnownHttpVerb Head
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KnownHttpVerb.NativeFieldInfoPtr_Head, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KnownHttpVerb>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KnownHttpVerb.NativeFieldInfoPtr_Head, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x0007BB98 File Offset: 0x00079D98
		// (set) Token: 0x0600180D RID: 6157 RVA: 0x0007BBC3 File Offset: 0x00079DC3
		public unsafe static KnownHttpVerb Put
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KnownHttpVerb.NativeFieldInfoPtr_Put, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KnownHttpVerb>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KnownHttpVerb.NativeFieldInfoPtr_Put, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x0007BBD8 File Offset: 0x00079DD8
		// (set) Token: 0x0600180F RID: 6159 RVA: 0x0007BC03 File Offset: 0x00079E03
		public unsafe static KnownHttpVerb Post
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KnownHttpVerb.NativeFieldInfoPtr_Post, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KnownHttpVerb>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KnownHttpVerb.NativeFieldInfoPtr_Post, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x0007BC18 File Offset: 0x00079E18
		// (set) Token: 0x06001811 RID: 6161 RVA: 0x0007BC43 File Offset: 0x00079E43
		public unsafe static KnownHttpVerb MkCol
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(KnownHttpVerb.NativeFieldInfoPtr_MkCol, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<KnownHttpVerb>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(KnownHttpVerb.NativeFieldInfoPtr_MkCol, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040013DA RID: 5082
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x040013DB RID: 5083
		private static readonly IntPtr NativeFieldInfoPtr_RequireContentBody;

		// Token: 0x040013DC RID: 5084
		private static readonly IntPtr NativeFieldInfoPtr_ContentBodyNotAllowed;

		// Token: 0x040013DD RID: 5085
		private static readonly IntPtr NativeFieldInfoPtr_ConnectRequest;

		// Token: 0x040013DE RID: 5086
		private static readonly IntPtr NativeFieldInfoPtr_ExpectNoContentResponse;

		// Token: 0x040013DF RID: 5087
		private static readonly IntPtr NativeFieldInfoPtr_NamedHeaders;

		// Token: 0x040013E0 RID: 5088
		private static readonly IntPtr NativeFieldInfoPtr_Get;

		// Token: 0x040013E1 RID: 5089
		private static readonly IntPtr NativeFieldInfoPtr_Connect;

		// Token: 0x040013E2 RID: 5090
		private static readonly IntPtr NativeFieldInfoPtr_Head;

		// Token: 0x040013E3 RID: 5091
		private static readonly IntPtr NativeFieldInfoPtr_Put;

		// Token: 0x040013E4 RID: 5092
		private static readonly IntPtr NativeFieldInfoPtr_Post;

		// Token: 0x040013E5 RID: 5093
		private static readonly IntPtr NativeFieldInfoPtr_MkCol;

		// Token: 0x040013E6 RID: 5094
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x040013E7 RID: 5095
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_KnownHttpVerb_String_0;
	}
}
