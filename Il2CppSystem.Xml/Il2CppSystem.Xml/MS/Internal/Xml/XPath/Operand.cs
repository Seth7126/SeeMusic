using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200027E RID: 638
	public class Operand : AstNode
	{
		// Token: 0x06003200 RID: 12800 RVA: 0x0010C168 File Offset: 0x0010A368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559046, XrefRangeEnd = 559048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Operand(string val)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Operand>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operand.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x0010C1CC File Offset: 0x0010A3CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 559053, RefRangeEnd = 559054, XrefRangeStart = 559048, XrefRangeEnd = 559053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Operand(double val)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Operand>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Operand.NativeMethodInfoPtr__ctor_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06003202 RID: 12802 RVA: 0x0010C22C File Offset: 0x0010A42C
		public unsafe override AstNode.AstType Type
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 506384, RefRangeEnd = 506387, XrefRangeStart = 506384, XrefRangeEnd = 506387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Operand.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06003203 RID: 12803 RVA: 0x0010C288 File Offset: 0x0010A488
		public unsafe override XPathResultType ReturnType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Operand.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x0010C2E4 File Offset: 0x0010A4E4
		// Note: this type is marked as 'beforefieldinit'.
		static Operand()
		{
			Il2CppClassPointerStore<Operand>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.XPath", "Operand");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Operand>.NativeClassPtr);
			Operand.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operand>.NativeClassPtr, "_type");
			Operand.NativeFieldInfoPtr__val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Operand>.NativeClassPtr, "_val");
			Operand.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operand>.NativeClassPtr, 100669888);
			Operand.NativeMethodInfoPtr__ctor_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operand>.NativeClassPtr, 100669889);
			Operand.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operand>.NativeClassPtr, 100669890);
			Operand.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Operand>.NativeClassPtr, 100669891);
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x0010B5F8 File Offset: 0x001097F8
		public Operand(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06003206 RID: 12806 RVA: 0x0010C38C File Offset: 0x0010A58C
		// (set) Token: 0x06003207 RID: 12807 RVA: 0x0010C3B4 File Offset: 0x0010A5B4
		public unsafe XPathResultType _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operand.NativeFieldInfoPtr__type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operand.NativeFieldInfoPtr__type)) = value;
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06003208 RID: 12808 RVA: 0x0010C3D8 File Offset: 0x0010A5D8
		// (set) Token: 0x06003209 RID: 12809 RVA: 0x0010C40C File Offset: 0x0010A60C
		public unsafe Object _val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operand.NativeFieldInfoPtr__val);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Operand.NativeFieldInfoPtr__val), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040027A1 RID: 10145
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x040027A2 RID: 10146
		private static readonly IntPtr NativeFieldInfoPtr__val;

		// Token: 0x040027A3 RID: 10147
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040027A4 RID: 10148
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_0;

		// Token: 0x040027A5 RID: 10149
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0;

		// Token: 0x040027A6 RID: 10150
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0;
	}
}
