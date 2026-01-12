using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Text;

namespace Il2CppSystem.Xml.Serialization
{
	// Token: 0x0200010E RID: 270
	public class XmlChoiceIdentifierAttribute : Attribute
	{
		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x0600162A RID: 5674 RVA: 0x0007C268 File Offset: 0x0007A468
		public unsafe string MemberName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516083, XrefRangeEnd = 516085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlChoiceIdentifierAttribute.NativeMethodInfoPtr_get_MemberName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x0007C2B4 File Offset: 0x0007A4B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 516085, XrefRangeEnd = 516091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKeyHash(StringBuilder sb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sb);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlChoiceIdentifierAttribute.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x0007C310 File Offset: 0x0007A510
		// Note: this type is marked as 'beforefieldinit'.
		static XmlChoiceIdentifierAttribute()
		{
			Il2CppClassPointerStore<XmlChoiceIdentifierAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Serialization", "XmlChoiceIdentifierAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlChoiceIdentifierAttribute>.NativeClassPtr);
			XmlChoiceIdentifierAttribute.NativeFieldInfoPtr_memberName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlChoiceIdentifierAttribute>.NativeClassPtr, "memberName");
			XmlChoiceIdentifierAttribute.NativeMethodInfoPtr_get_MemberName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlChoiceIdentifierAttribute>.NativeClassPtr, 100666481);
			XmlChoiceIdentifierAttribute.NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlChoiceIdentifierAttribute>.NativeClassPtr, 100666482);
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x00002428 File Offset: 0x00000628
		public XmlChoiceIdentifierAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x0007C37C File Offset: 0x0007A57C
		// (set) Token: 0x0600162F RID: 5679 RVA: 0x0007C3A5 File Offset: 0x0007A5A5
		public unsafe string memberName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlChoiceIdentifierAttribute.NativeFieldInfoPtr_memberName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlChoiceIdentifierAttribute.NativeFieldInfoPtr_memberName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001294 RID: 4756
		private static readonly IntPtr NativeFieldInfoPtr_memberName;

		// Token: 0x04001295 RID: 4757
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberName_Public_get_String_0;

		// Token: 0x04001296 RID: 4758
		private static readonly IntPtr NativeMethodInfoPtr_AddKeyHash_Internal_Void_StringBuilder_0;
	}
}
