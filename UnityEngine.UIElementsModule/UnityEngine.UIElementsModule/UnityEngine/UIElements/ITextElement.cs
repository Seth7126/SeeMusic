using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x020000BB RID: 187
	public class ITextElement : Il2CppObjectBase
	{
		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x00031128 File Offset: 0x0002F328
		public unsafe virtual string text
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextElement.NativeMethodInfoPtr_get_text_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0003117E File Offset: 0x0002F37E
		// Note: this type is marked as 'beforefieldinit'.
		static ITextElement()
		{
			Il2CppClassPointerStore<ITextElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ITextElement");
			ITextElement.NativeMethodInfoPtr_get_text_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextElement>.NativeClassPtr, 100664481);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x000069D2 File Offset: 0x00004BD2
		public ITextElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006DA RID: 1754
		private static readonly IntPtr NativeMethodInfoPtr_get_text_Public_Abstract_Virtual_New_get_String_0;
	}
}
