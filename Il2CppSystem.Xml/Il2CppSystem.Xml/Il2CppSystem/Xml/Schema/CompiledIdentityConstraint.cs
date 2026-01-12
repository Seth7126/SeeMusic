using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x02000157 RID: 343
	public class CompiledIdentityConstraint : Object
	{
		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001B4B RID: 6987 RVA: 0x000977EC File Offset: 0x000959EC
		public unsafe CompiledIdentityConstraint.ConstraintRole Role
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompiledIdentityConstraint.NativeMethodInfoPtr_get_Role_Public_get_ConstraintRole_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001B4C RID: 6988 RVA: 0x0009783C File Offset: 0x00095A3C
		public unsafe Asttree Selector
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompiledIdentityConstraint.NativeMethodInfoPtr_get_Selector_Public_get_Asttree_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Asttree>(intPtr3) : null;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x00097894 File Offset: 0x00095A94
		public unsafe Il2CppReferenceArray<Asttree> Fields
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompiledIdentityConstraint.NativeMethodInfoPtr_get_Fields_Public_get_Il2CppReferenceArray_1_Asttree_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Asttree>>(intPtr3) : null;
			}
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x000978EC File Offset: 0x00095AEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 523270, XrefRangeEnd = 523278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompiledIdentityConstraint()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompiledIdentityConstraint.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x00097938 File Offset: 0x00095B38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 523313, RefRangeEnd = 523315, XrefRangeStart = 523278, XrefRangeEnd = 523313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompiledIdentityConstraint(XmlSchemaIdentityConstraint constraint, XmlNamespaceManager nsmgr)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(constraint);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nsmgr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompiledIdentityConstraint.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaIdentityConstraint_XmlNamespaceManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x000979B4 File Offset: 0x00095BB4
		// Note: this type is marked as 'beforefieldinit'.
		static CompiledIdentityConstraint()
		{
			Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "CompiledIdentityConstraint");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr);
			CompiledIdentityConstraint.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, "name");
			CompiledIdentityConstraint.NativeFieldInfoPtr_role = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, "role");
			CompiledIdentityConstraint.NativeFieldInfoPtr_selector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, "selector");
			CompiledIdentityConstraint.NativeFieldInfoPtr_fields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, "fields");
			CompiledIdentityConstraint.NativeFieldInfoPtr_refer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, "refer");
			CompiledIdentityConstraint.NativeFieldInfoPtr_Empty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, "Empty");
			CompiledIdentityConstraint.NativeMethodInfoPtr_get_Role_Public_get_ConstraintRole_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, 100667118);
			CompiledIdentityConstraint.NativeMethodInfoPtr_get_Selector_Public_get_Asttree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, 100667119);
			CompiledIdentityConstraint.NativeMethodInfoPtr_get_Fields_Public_get_Il2CppReferenceArray_1_Asttree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, 100667120);
			CompiledIdentityConstraint.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, 100667121);
			CompiledIdentityConstraint.NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaIdentityConstraint_XmlNamespaceManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompiledIdentityConstraint>.NativeClassPtr, 100667122);
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000021EC File Offset: 0x000003EC
		public CompiledIdentityConstraint(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001B52 RID: 6994 RVA: 0x00097AC0 File Offset: 0x00095CC0
		// (set) Token: 0x06001B53 RID: 6995 RVA: 0x00097AF4 File Offset: 0x00095CF4
		public unsafe XmlQualifiedName name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_name);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_name), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001B54 RID: 6996 RVA: 0x00097B1C File Offset: 0x00095D1C
		// (set) Token: 0x06001B55 RID: 6997 RVA: 0x00097B44 File Offset: 0x00095D44
		public unsafe CompiledIdentityConstraint.ConstraintRole role
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_role);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_role)) = value;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x00097B68 File Offset: 0x00095D68
		// (set) Token: 0x06001B57 RID: 6999 RVA: 0x00097B9C File Offset: 0x00095D9C
		public unsafe Asttree selector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_selector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Asttree>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_selector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001B58 RID: 7000 RVA: 0x00097BC4 File Offset: 0x00095DC4
		// (set) Token: 0x06001B59 RID: 7001 RVA: 0x00097BF8 File Offset: 0x00095DF8
		public unsafe Il2CppReferenceArray<Asttree> fields
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_fields);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Asttree>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_fields), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001B5A RID: 7002 RVA: 0x00097C20 File Offset: 0x00095E20
		// (set) Token: 0x06001B5B RID: 7003 RVA: 0x00097C54 File Offset: 0x00095E54
		public unsafe XmlQualifiedName refer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_refer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompiledIdentityConstraint.NativeFieldInfoPtr_refer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001B5C RID: 7004 RVA: 0x00097C7C File Offset: 0x00095E7C
		// (set) Token: 0x06001B5D RID: 7005 RVA: 0x00097CA7 File Offset: 0x00095EA7
		public unsafe static CompiledIdentityConstraint Empty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CompiledIdentityConstraint.NativeFieldInfoPtr_Empty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompiledIdentityConstraint>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompiledIdentityConstraint.NativeFieldInfoPtr_Empty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001614 RID: 5652
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04001615 RID: 5653
		private static readonly IntPtr NativeFieldInfoPtr_role;

		// Token: 0x04001616 RID: 5654
		private static readonly IntPtr NativeFieldInfoPtr_selector;

		// Token: 0x04001617 RID: 5655
		private static readonly IntPtr NativeFieldInfoPtr_fields;

		// Token: 0x04001618 RID: 5656
		private static readonly IntPtr NativeFieldInfoPtr_refer;

		// Token: 0x04001619 RID: 5657
		private static readonly IntPtr NativeFieldInfoPtr_Empty;

		// Token: 0x0400161A RID: 5658
		private static readonly IntPtr NativeMethodInfoPtr_get_Role_Public_get_ConstraintRole_0;

		// Token: 0x0400161B RID: 5659
		private static readonly IntPtr NativeMethodInfoPtr_get_Selector_Public_get_Asttree_0;

		// Token: 0x0400161C RID: 5660
		private static readonly IntPtr NativeMethodInfoPtr_get_Fields_Public_get_Il2CppReferenceArray_1_Asttree_0;

		// Token: 0x0400161D RID: 5661
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400161E RID: 5662
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_XmlSchemaIdentityConstraint_XmlNamespaceManager_0;

		// Token: 0x02000158 RID: 344
		public enum ConstraintRole
		{
			// Token: 0x04001620 RID: 5664
			Unique,
			// Token: 0x04001621 RID: 5665
			Key,
			// Token: 0x04001622 RID: 5666
			Keyref
		}
	}
}
