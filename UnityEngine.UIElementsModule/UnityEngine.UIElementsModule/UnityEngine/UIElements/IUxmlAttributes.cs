using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B9 RID: 697
	public class IUxmlAttributes : Il2CppObjectBase
	{
		// Token: 0x060025AB RID: 9643 RVA: 0x000B260C File Offset: 0x000B080C
		[CallerCount(0)]
		public unsafe virtual bool TryGetAttributeValue(string attributeName, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(attributeName);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IUxmlAttributes.NativeMethodInfoPtr_TryGetAttributeValue_Public_Abstract_Virtual_New_Boolean_String_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x000B26A5 File Offset: 0x000B08A5
		// Note: this type is marked as 'beforefieldinit'.
		static IUxmlAttributes()
		{
			Il2CppClassPointerStore<IUxmlAttributes>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IUxmlAttributes");
			IUxmlAttributes.NativeMethodInfoPtr_TryGetAttributeValue_Public_Abstract_Virtual_New_Boolean_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IUxmlAttributes>.NativeClassPtr, 100667740);
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IUxmlAttributes(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001A8E RID: 6798
		private static readonly IntPtr NativeMethodInfoPtr_TryGetAttributeValue_Public_Abstract_Virtual_New_Boolean_String_byref_String_0;
	}
}
