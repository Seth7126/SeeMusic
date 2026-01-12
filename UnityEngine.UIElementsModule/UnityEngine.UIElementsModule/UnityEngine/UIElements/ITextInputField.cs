using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200018A RID: 394
	public class ITextInputField : Il2CppObjectBase
	{
		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x00063B54 File Offset: 0x00061D54
		public unsafe virtual bool hasFocus
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_get_hasFocus_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x00063BB0 File Offset: 0x00061DB0
		public unsafe virtual bool doubleClickSelectsWord
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_get_doubleClickSelectsWord_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x00063C0C File Offset: 0x00061E0C
		public unsafe virtual bool tripleClickSelectsLine
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_get_tripleClickSelectsLine_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x00063C68 File Offset: 0x00061E68
		public unsafe virtual bool isReadOnly
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_get_isReadOnly_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x00063CC4 File Offset: 0x00061EC4
		public unsafe virtual bool isDelayed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_get_isDelayed_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x00063D20 File Offset: 0x00061F20
		public unsafe virtual bool isPasswordField
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_get_isPasswordField_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x00063D7C File Offset: 0x00061F7C
		public unsafe virtual TextEditorEngine editorEngine
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_get_editorEngine_Public_Abstract_Virtual_New_get_TextEditorEngine_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextEditorEngine>(intPtr3) : null;
			}
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x00063DE0 File Offset: 0x00061FE0
		[CallerCount(0)]
		public unsafe virtual void SyncTextEngine()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_SyncTextEngine_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x00063E30 File Offset: 0x00062030
		[CallerCount(0)]
		public unsafe virtual bool AcceptCharacter(char c)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_AcceptCharacter_Public_Abstract_Virtual_New_Boolean_Char_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x00063EA0 File Offset: 0x000620A0
		[CallerCount(0)]
		public unsafe virtual string CullString(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_CullString_Public_Abstract_Virtual_New_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x00063F10 File Offset: 0x00062110
		[CallerCount(0)]
		public unsafe virtual void UpdateText(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_UpdateText_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x00063F74 File Offset: 0x00062174
		[CallerCount(0)]
		public unsafe virtual void UpdateValueFromText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITextInputField.NativeMethodInfoPtr_UpdateValueFromText_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x00063FC4 File Offset: 0x000621C4
		// Note: this type is marked as 'beforefieldinit'.
		static ITextInputField()
		{
			Il2CppClassPointerStore<ITextInputField>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ITextInputField");
			ITextInputField.NativeMethodInfoPtr_get_hasFocus_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665690);
			ITextInputField.NativeMethodInfoPtr_get_doubleClickSelectsWord_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665691);
			ITextInputField.NativeMethodInfoPtr_get_tripleClickSelectsLine_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665692);
			ITextInputField.NativeMethodInfoPtr_get_isReadOnly_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665693);
			ITextInputField.NativeMethodInfoPtr_get_isDelayed_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665694);
			ITextInputField.NativeMethodInfoPtr_get_isPasswordField_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665695);
			ITextInputField.NativeMethodInfoPtr_get_editorEngine_Public_Abstract_Virtual_New_get_TextEditorEngine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665696);
			ITextInputField.NativeMethodInfoPtr_SyncTextEngine_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665697);
			ITextInputField.NativeMethodInfoPtr_AcceptCharacter_Public_Abstract_Virtual_New_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665698);
			ITextInputField.NativeMethodInfoPtr_CullString_Public_Abstract_Virtual_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665699);
			ITextInputField.NativeMethodInfoPtr_UpdateText_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665700);
			ITextInputField.NativeMethodInfoPtr_UpdateValueFromText_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITextInputField>.NativeClassPtr, 100665701);
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x000069D2 File Offset: 0x00004BD2
		public ITextInputField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E69 RID: 3689
		private static readonly IntPtr NativeMethodInfoPtr_get_hasFocus_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000E6A RID: 3690
		private static readonly IntPtr NativeMethodInfoPtr_get_doubleClickSelectsWord_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000E6B RID: 3691
		private static readonly IntPtr NativeMethodInfoPtr_get_tripleClickSelectsLine_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000E6C RID: 3692
		private static readonly IntPtr NativeMethodInfoPtr_get_isReadOnly_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000E6D RID: 3693
		private static readonly IntPtr NativeMethodInfoPtr_get_isDelayed_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000E6E RID: 3694
		private static readonly IntPtr NativeMethodInfoPtr_get_isPasswordField_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x04000E6F RID: 3695
		private static readonly IntPtr NativeMethodInfoPtr_get_editorEngine_Public_Abstract_Virtual_New_get_TextEditorEngine_0;

		// Token: 0x04000E70 RID: 3696
		private static readonly IntPtr NativeMethodInfoPtr_SyncTextEngine_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000E71 RID: 3697
		private static readonly IntPtr NativeMethodInfoPtr_AcceptCharacter_Public_Abstract_Virtual_New_Boolean_Char_0;

		// Token: 0x04000E72 RID: 3698
		private static readonly IntPtr NativeMethodInfoPtr_CullString_Public_Abstract_Virtual_New_String_String_0;

		// Token: 0x04000E73 RID: 3699
		private static readonly IntPtr NativeMethodInfoPtr_UpdateText_Public_Abstract_Virtual_New_Void_String_0;

		// Token: 0x04000E74 RID: 3700
		private static readonly IntPtr NativeMethodInfoPtr_UpdateValueFromText_Public_Abstract_Virtual_New_Void_0;
	}
}
