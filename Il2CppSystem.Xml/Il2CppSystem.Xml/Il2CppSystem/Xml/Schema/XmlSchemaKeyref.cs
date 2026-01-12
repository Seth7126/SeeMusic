using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200022E RID: 558
	public class XmlSchemaKeyref : XmlSchemaIdentityConstraint
	{
		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06002AAF RID: 10927 RVA: 0x000E4D68 File Offset: 0x000E2F68
		// (set) Token: 0x06002AB0 RID: 10928 RVA: 0x000E4DC0 File Offset: 0x000E2FC0
		public unsafe XmlQualifiedName Refer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaKeyref.NativeMethodInfoPtr_get_Refer_Public_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 545244, RefRangeEnd = 545245, XrefRangeStart = 545235, XrefRangeEnd = 545244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaKeyref.NativeMethodInfoPtr_set_Refer_Public_set_Void_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x000E4E1C File Offset: 0x000E301C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 545251, RefRangeEnd = 545252, XrefRangeStart = 545245, XrefRangeEnd = 545251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlSchemaKeyref()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlSchemaKeyref>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlSchemaKeyref.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x000E4E68 File Offset: 0x000E3068
		// Note: this type is marked as 'beforefieldinit'.
		static XmlSchemaKeyref()
		{
			Il2CppClassPointerStore<XmlSchemaKeyref>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "XmlSchemaKeyref");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlSchemaKeyref>.NativeClassPtr);
			XmlSchemaKeyref.NativeFieldInfoPtr_refer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlSchemaKeyref>.NativeClassPtr, "refer");
			XmlSchemaKeyref.NativeMethodInfoPtr_get_Refer_Public_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaKeyref>.NativeClassPtr, 100668911);
			XmlSchemaKeyref.NativeMethodInfoPtr_set_Refer_Public_set_Void_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaKeyref>.NativeClassPtr, 100668912);
			XmlSchemaKeyref.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlSchemaKeyref>.NativeClassPtr, 100668913);
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000E4CD8 File Offset: 0x000E2ED8
		public XmlSchemaKeyref(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06002AB4 RID: 10932 RVA: 0x000E4EE8 File Offset: 0x000E30E8
		// (set) Token: 0x06002AB5 RID: 10933 RVA: 0x000E4F1C File Offset: 0x000E311C
		public unsafe XmlQualifiedName refer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaKeyref.NativeFieldInfoPtr_refer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlSchemaKeyref.NativeFieldInfoPtr_refer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002159 RID: 8537
		private static readonly IntPtr NativeFieldInfoPtr_refer;

		// Token: 0x0400215A RID: 8538
		private static readonly IntPtr NativeMethodInfoPtr_get_Refer_Public_get_XmlQualifiedName_0;

		// Token: 0x0400215B RID: 8539
		private static readonly IntPtr NativeMethodInfoPtr_set_Refer_Public_set_Void_XmlQualifiedName_0;

		// Token: 0x0400215C RID: 8540
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
