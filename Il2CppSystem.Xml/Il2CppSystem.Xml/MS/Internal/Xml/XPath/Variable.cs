using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000282 RID: 642
	public class Variable : AstNode
	{
		// Token: 0x0600321C RID: 12828 RVA: 0x0010C8EC File Offset: 0x0010AAEC
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Variable(string name, string prefix)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Variable>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Variable.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x0600321D RID: 12829 RVA: 0x0010C968 File Offset: 0x0010AB68
		public unsafe override AstNode.AstType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Variable.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x0600321E RID: 12830 RVA: 0x0010C9C4 File Offset: 0x0010ABC4
		public unsafe override XPathResultType ReturnType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Variable.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x0010CA20 File Offset: 0x0010AC20
		// Note: this type is marked as 'beforefieldinit'.
		static Variable()
		{
			Il2CppClassPointerStore<Variable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.XPath", "Variable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Variable>.NativeClassPtr);
			Variable.NativeFieldInfoPtr__localname = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variable>.NativeClassPtr, "_localname");
			Variable.NativeFieldInfoPtr__prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Variable>.NativeClassPtr, "_prefix");
			Variable.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Variable>.NativeClassPtr, 100669899);
			Variable.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Variable>.NativeClassPtr, 100669900);
			Variable.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Variable>.NativeClassPtr, 100669901);
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x0010B5F8 File Offset: 0x001097F8
		public Variable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06003221 RID: 12833 RVA: 0x0010CAB4 File Offset: 0x0010ACB4
		// (set) Token: 0x06003222 RID: 12834 RVA: 0x0010CADD File Offset: 0x0010ACDD
		public unsafe string _localname
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Variable.NativeFieldInfoPtr__localname);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Variable.NativeFieldInfoPtr__localname), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06003223 RID: 12835 RVA: 0x0010CB04 File Offset: 0x0010AD04
		// (set) Token: 0x06003224 RID: 12836 RVA: 0x0010CB2D File Offset: 0x0010AD2D
		public unsafe string _prefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Variable.NativeFieldInfoPtr__prefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Variable.NativeFieldInfoPtr__prefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040027C1 RID: 10177
		private static readonly IntPtr NativeFieldInfoPtr__localname;

		// Token: 0x040027C2 RID: 10178
		private static readonly IntPtr NativeFieldInfoPtr__prefix;

		// Token: 0x040027C3 RID: 10179
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x040027C4 RID: 10180
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0;

		// Token: 0x040027C5 RID: 10181
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0;
	}
}
