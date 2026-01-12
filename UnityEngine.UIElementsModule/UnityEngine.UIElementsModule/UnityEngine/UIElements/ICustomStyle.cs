using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x0200026C RID: 620
	public class ICustomStyle : Il2CppObjectBase
	{
		// Token: 0x060020BF RID: 8383 RVA: 0x0009A8A0 File Offset: 0x00098AA0
		[CallerCount(0)]
		public unsafe virtual bool TryGetValue(CustomStyleProperty<float> property, out float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Single_byref_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x0009A92C File Offset: 0x00098B2C
		[CallerCount(0)]
		public unsafe virtual bool TryGetValue(CustomStyleProperty<int> property, out int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Int32_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x0009A9B8 File Offset: 0x00098BB8
		[CallerCount(0)]
		public unsafe virtual bool TryGetValue(CustomStyleProperty<Color> property, out Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Color_byref_Color_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x0009AA44 File Offset: 0x00098C44
		[CallerCount(0)]
		public unsafe virtual bool TryGetValue(CustomStyleProperty<Texture2D> property, out Texture2D value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Texture2D_byref_Texture2D_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Texture2D(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x0009AAEC File Offset: 0x00098CEC
		[CallerCount(0)]
		public unsafe virtual bool TryGetValue(CustomStyleProperty<Sprite> property, out Sprite value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Sprite_byref_Sprite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Sprite(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x0009AB94 File Offset: 0x00098D94
		[CallerCount(0)]
		public unsafe virtual bool TryGetValue(CustomStyleProperty<VectorImage> property, out VectorImage value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_VectorImage_byref_VectorImage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new VectorImage(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x0009AC3C File Offset: 0x00098E3C
		[CallerCount(0)]
		public unsafe virtual bool TryGetValue(CustomStyleProperty<string> property, out string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(property));
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_String_byref_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			value = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x0009ACDC File Offset: 0x00098EDC
		// Note: this type is marked as 'beforefieldinit'.
		static ICustomStyle()
		{
			Il2CppClassPointerStore<ICustomStyle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ICustomStyle");
			ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomStyle>.NativeClassPtr, 100667112);
			ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomStyle>.NativeClassPtr, 100667113);
			ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Color_byref_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomStyle>.NativeClassPtr, 100667114);
			ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Texture2D_byref_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomStyle>.NativeClassPtr, 100667115);
			ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Sprite_byref_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomStyle>.NativeClassPtr, 100667116);
			ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_VectorImage_byref_VectorImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomStyle>.NativeClassPtr, 100667117);
			ICustomStyle.NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ICustomStyle>.NativeClassPtr, 100667118);
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x000069D2 File Offset: 0x00004BD2
		public ICustomStyle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001697 RID: 5783
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Single_byref_Single_0;

		// Token: 0x04001698 RID: 5784
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Int32_byref_Int32_0;

		// Token: 0x04001699 RID: 5785
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Color_byref_Color_0;

		// Token: 0x0400169A RID: 5786
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Texture2D_byref_Texture2D_0;

		// Token: 0x0400169B RID: 5787
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_Sprite_byref_Sprite_0;

		// Token: 0x0400169C RID: 5788
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_VectorImage_byref_VectorImage_0;

		// Token: 0x0400169D RID: 5789
		private static readonly IntPtr NativeMethodInfoPtr_TryGetValue_Public_Abstract_Virtual_New_Boolean_CustomStyleProperty_1_String_byref_String_0;
	}
}
