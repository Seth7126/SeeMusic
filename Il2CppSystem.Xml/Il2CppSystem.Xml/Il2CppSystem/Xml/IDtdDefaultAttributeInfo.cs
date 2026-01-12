using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x0200002A RID: 42
	public class IDtdDefaultAttributeInfo : Il2CppObjectBase
	{
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000FD84 File Offset: 0x0000DF84
		public unsafe virtual string DefaultValueExpanded
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDtdDefaultAttributeInfo.NativeMethodInfoPtr_get_DefaultValueExpanded_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000FDDC File Offset: 0x0000DFDC
		public unsafe virtual Object DefaultValueTyped
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDtdDefaultAttributeInfo.NativeMethodInfoPtr_get_DefaultValueTyped_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000FE40 File Offset: 0x0000E040
		public unsafe virtual int ValueLineNumber
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDtdDefaultAttributeInfo.NativeMethodInfoPtr_get_ValueLineNumber_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000FE9C File Offset: 0x0000E09C
		public unsafe virtual int ValueLinePosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDtdDefaultAttributeInfo.NativeMethodInfoPtr_get_ValueLinePosition_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000FEF8 File Offset: 0x0000E0F8
		// Note: this type is marked as 'beforefieldinit'.
		static IDtdDefaultAttributeInfo()
		{
			Il2CppClassPointerStore<IDtdDefaultAttributeInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "IDtdDefaultAttributeInfo");
			IDtdDefaultAttributeInfo.NativeMethodInfoPtr_get_DefaultValueExpanded_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDtdDefaultAttributeInfo>.NativeClassPtr, 100663623);
			IDtdDefaultAttributeInfo.NativeMethodInfoPtr_get_DefaultValueTyped_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDtdDefaultAttributeInfo>.NativeClassPtr, 100663624);
			IDtdDefaultAttributeInfo.NativeMethodInfoPtr_get_ValueLineNumber_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDtdDefaultAttributeInfo>.NativeClassPtr, 100663625);
			IDtdDefaultAttributeInfo.NativeMethodInfoPtr_get_ValueLinePosition_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDtdDefaultAttributeInfo>.NativeClassPtr, 100663626);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000F896 File Offset: 0x0000DA96
		public IDtdDefaultAttributeInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueExpanded_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueTyped_Public_Abstract_Virtual_New_get_Object_0;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueLineNumber_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeMethodInfoPtr_get_ValueLinePosition_Public_Abstract_Virtual_New_get_Int32_0;
	}
}
