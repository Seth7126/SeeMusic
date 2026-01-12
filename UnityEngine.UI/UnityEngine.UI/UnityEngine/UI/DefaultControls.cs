using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UI
{
	// Token: 0x0200000F RID: 15
	public static class DefaultControls : Object
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000050A4 File Offset: 0x000032A4
		public unsafe static DefaultControls.IFactoryControls factory
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988132, XrefRangeEnd = 988136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_get_factory_Public_Static_get_IFactoryControls_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DefaultControls.IFactoryControls>(intPtr3) : null;
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000050EC File Offset: 0x000032EC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 988150, RefRangeEnd = 988161, XrefRangeStart = 988136, XrefRangeEnd = 988150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateUIElementRoot(string name, Vector2 size, Il2CppReferenceArray<Type> components = null)
		{
			if (components == null)
			{
				components = new Il2CppReferenceArray<Type>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(components);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateUIElementRoot_Private_Static_GameObject_String_Vector2_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000518C File Offset: 0x0000338C
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 988172, RefRangeEnd = 988196, XrefRangeStart = 988161, XrefRangeEnd = 988172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateUIObject(string name, GameObject parent, Il2CppReferenceArray<Type> components = null)
		{
			if (components == null)
			{
				components = new Il2CppReferenceArray<Type>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(components);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateUIObject_Private_Static_GameObject_String_GameObject_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005230 File Offset: 0x00003430
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 988206, RefRangeEnd = 988212, XrefRangeStart = 988196, XrefRangeEnd = 988206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDefaultTextValues(Text lbl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lbl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_SetDefaultTextValues_Private_Static_Void_Text_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000527C File Offset: 0x0000347C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988212, XrefRangeEnd = 988215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDefaultColorTransitionValues(Selectable slider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_SetDefaultColorTransitionValues_Private_Static_Void_Selectable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000052C8 File Offset: 0x000034C8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 988227, RefRangeEnd = 988231, XrefRangeStart = 988215, XrefRangeEnd = 988227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetParentAndAlign(GameObject child, GameObject parent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_SetParentAndAlign_Private_Static_Void_GameObject_GameObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000532C File Offset: 0x0000352C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 988241, RefRangeEnd = 988243, XrefRangeStart = 988231, XrefRangeEnd = 988241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetLayerRecursively(GameObject go, int layer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(go);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_SetLayerRecursively_Private_Static_Void_GameObject_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000538C File Offset: 0x0000358C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988243, XrefRangeEnd = 988284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreatePanel(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreatePanel_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000053F0 File Offset: 0x000035F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988284, XrefRangeEnd = 988350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateButton(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateButton_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00005454 File Offset: 0x00003654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988350, XrefRangeEnd = 988374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateText(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateText_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000054B8 File Offset: 0x000036B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988374, XrefRangeEnd = 988396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateImage(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateImage_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000551C File Offset: 0x0000371C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988396, XrefRangeEnd = 988418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateRawImage(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateRawImage_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00005580 File Offset: 0x00003780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988418, XrefRangeEnd = 988539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateSlider(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateSlider_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000055E4 File Offset: 0x000037E4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 988617, RefRangeEnd = 988620, XrefRangeStart = 988539, XrefRangeEnd = 988617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateScrollbar(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateScrollbar_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00005648 File Offset: 0x00003848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988620, XrefRangeEnd = 988713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateToggle(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateToggle_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000056AC File Offset: 0x000038AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988713, XrefRangeEnd = 988810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateInputField(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateInputField_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005710 File Offset: 0x00003910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988810, XrefRangeEnd = 989121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateDropdown(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateDropdown_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005774 File Offset: 0x00003974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 989121, XrefRangeEnd = 989267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameObject CreateScrollView(DefaultControls.Resources resources)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(resources));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.NativeMethodInfoPtr_CreateScrollView_Public_Static_GameObject_Resources_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000057D7 File Offset: 0x000039D7
		public static GameObject CreateUIElementRoot(string name, Vector2 size, params Type[] components)
		{
			return DefaultControls.CreateUIElementRoot(name, size, new Il2CppReferenceArray<Type>(components));
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000057EF File Offset: 0x000039EF
		public static GameObject CreateUIObject(string name, GameObject parent, params Type[] components)
		{
			return DefaultControls.CreateUIObject(name, parent, new Il2CppReferenceArray<Type>(components));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005808 File Offset: 0x00003A08
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultControls()
		{
			Il2CppClassPointerStore<DefaultControls>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "DefaultControls");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr);
			DefaultControls.NativeFieldInfoPtr_m_CurrentFactory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "m_CurrentFactory");
			DefaultControls.NativeFieldInfoPtr_kWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "kWidth");
			DefaultControls.NativeFieldInfoPtr_kThickHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "kThickHeight");
			DefaultControls.NativeFieldInfoPtr_kThinHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "kThinHeight");
			DefaultControls.NativeFieldInfoPtr_s_ThickElementSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "s_ThickElementSize");
			DefaultControls.NativeFieldInfoPtr_s_ThinElementSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "s_ThinElementSize");
			DefaultControls.NativeFieldInfoPtr_s_ImageElementSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "s_ImageElementSize");
			DefaultControls.NativeFieldInfoPtr_s_DefaultSelectableColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "s_DefaultSelectableColor");
			DefaultControls.NativeFieldInfoPtr_s_PanelColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "s_PanelColor");
			DefaultControls.NativeFieldInfoPtr_s_TextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "s_TextColor");
			DefaultControls.NativeMethodInfoPtr_get_factory_Public_Static_get_IFactoryControls_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663385);
			DefaultControls.NativeMethodInfoPtr_CreateUIElementRoot_Private_Static_GameObject_String_Vector2_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663386);
			DefaultControls.NativeMethodInfoPtr_CreateUIObject_Private_Static_GameObject_String_GameObject_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663387);
			DefaultControls.NativeMethodInfoPtr_SetDefaultTextValues_Private_Static_Void_Text_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663388);
			DefaultControls.NativeMethodInfoPtr_SetDefaultColorTransitionValues_Private_Static_Void_Selectable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663389);
			DefaultControls.NativeMethodInfoPtr_SetParentAndAlign_Private_Static_Void_GameObject_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663390);
			DefaultControls.NativeMethodInfoPtr_SetLayerRecursively_Private_Static_Void_GameObject_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663391);
			DefaultControls.NativeMethodInfoPtr_CreatePanel_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663392);
			DefaultControls.NativeMethodInfoPtr_CreateButton_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663393);
			DefaultControls.NativeMethodInfoPtr_CreateText_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663394);
			DefaultControls.NativeMethodInfoPtr_CreateImage_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663395);
			DefaultControls.NativeMethodInfoPtr_CreateRawImage_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663396);
			DefaultControls.NativeMethodInfoPtr_CreateSlider_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663397);
			DefaultControls.NativeMethodInfoPtr_CreateScrollbar_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663398);
			DefaultControls.NativeMethodInfoPtr_CreateToggle_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663399);
			DefaultControls.NativeMethodInfoPtr_CreateInputField_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663400);
			DefaultControls.NativeMethodInfoPtr_CreateDropdown_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663401);
			DefaultControls.NativeMethodInfoPtr_CreateScrollView_Public_Static_GameObject_Resources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, 100663402);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000025B8 File Offset: 0x000007B8
		public DefaultControls(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005A68 File Offset: 0x00003C68
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005A93 File Offset: 0x00003C93
		public unsafe static DefaultControls.IFactoryControls m_CurrentFactory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_m_CurrentFactory, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultControls.IFactoryControls>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_m_CurrentFactory, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005AA8 File Offset: 0x00003CA8
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00005AC6 File Offset: 0x00003CC6
		public unsafe static float kWidth
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_kWidth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_kWidth, (void*)(&value));
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005AD8 File Offset: 0x00003CD8
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00005AF6 File Offset: 0x00003CF6
		public unsafe static float kThickHeight
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_kThickHeight, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_kThickHeight, (void*)(&value));
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005B08 File Offset: 0x00003D08
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00005B26 File Offset: 0x00003D26
		public unsafe static float kThinHeight
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_kThinHeight, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_kThinHeight, (void*)(&value));
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005B38 File Offset: 0x00003D38
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00005B56 File Offset: 0x00003D56
		public unsafe static Vector2 s_ThickElementSize
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_s_ThickElementSize, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_s_ThickElementSize, (void*)(&value));
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00005B68 File Offset: 0x00003D68
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00005B86 File Offset: 0x00003D86
		public unsafe static Vector2 s_ThinElementSize
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_s_ThinElementSize, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_s_ThinElementSize, (void*)(&value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00005B98 File Offset: 0x00003D98
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00005BB6 File Offset: 0x00003DB6
		public unsafe static Vector2 s_ImageElementSize
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_s_ImageElementSize, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_s_ImageElementSize, (void*)(&value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005BC8 File Offset: 0x00003DC8
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00005BE6 File Offset: 0x00003DE6
		public unsafe static Color s_DefaultSelectableColor
		{
			get
			{
				Color color;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_s_DefaultSelectableColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_s_DefaultSelectableColor, (void*)(&value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005BF8 File Offset: 0x00003DF8
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00005C16 File Offset: 0x00003E16
		public unsafe static Color s_PanelColor
		{
			get
			{
				Color color;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_s_PanelColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_s_PanelColor, (void*)(&value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005C28 File Offset: 0x00003E28
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00005C46 File Offset: 0x00003E46
		public unsafe static Color s_TextColor
		{
			get
			{
				Color color;
				IL2CPP.il2cpp_field_static_get_value(DefaultControls.NativeFieldInfoPtr_s_TextColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultControls.NativeFieldInfoPtr_s_TextColor, (void*)(&value));
			}
		}

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentFactory;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeFieldInfoPtr_kWidth;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeFieldInfoPtr_kThickHeight;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeFieldInfoPtr_kThinHeight;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeFieldInfoPtr_s_ThickElementSize;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeFieldInfoPtr_s_ThinElementSize;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeFieldInfoPtr_s_ImageElementSize;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultSelectableColor;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_s_PanelColor;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_s_TextColor;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_get_factory_Public_Static_get_IFactoryControls_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_CreateUIElementRoot_Private_Static_GameObject_String_Vector2_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_CreateUIObject_Private_Static_GameObject_String_GameObject_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultTextValues_Private_Static_Void_Text_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultColorTransitionValues_Private_Static_Void_Selectable_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_SetParentAndAlign_Private_Static_Void_GameObject_GameObject_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_SetLayerRecursively_Private_Static_Void_GameObject_Int32_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_CreatePanel_Public_Static_GameObject_Resources_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_CreateButton_Public_Static_GameObject_Resources_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_CreateText_Public_Static_GameObject_Resources_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_CreateImage_Public_Static_GameObject_Resources_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_CreateRawImage_Public_Static_GameObject_Resources_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_CreateSlider_Public_Static_GameObject_Resources_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_CreateScrollbar_Public_Static_GameObject_Resources_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_CreateToggle_Public_Static_GameObject_Resources_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_CreateInputField_Public_Static_GameObject_Resources_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_CreateDropdown_Public_Static_GameObject_Resources_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_CreateScrollView_Public_Static_GameObject_Resources_0;

		// Token: 0x02000010 RID: 16
		public class IFactoryControls : Il2CppObjectBase
		{
			// Token: 0x060000D3 RID: 211 RVA: 0x00005C58 File Offset: 0x00003E58
			[CallerCount(0)]
			public unsafe virtual GameObject CreateGameObject(string name, Il2CppReferenceArray<Type> components = null)
			{
				if (components == null)
				{
					components = new Il2CppReferenceArray<Type>(0L);
				}
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(components);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultControls.IFactoryControls.NativeMethodInfoPtr_CreateGameObject_Public_Abstract_Virtual_New_GameObject_String_Il2CppReferenceArray_1_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}

			// Token: 0x060000D4 RID: 212 RVA: 0x00005CFD File Offset: 0x00003EFD
			public virtual GameObject CreateGameObject(string name, params Type[] components)
			{
				return this.CreateGameObject(name, new Il2CppReferenceArray<Type>(components));
			}

			// Token: 0x060000D5 RID: 213 RVA: 0x00005D12 File Offset: 0x00003F12
			// Note: this type is marked as 'beforefieldinit'.
			static IFactoryControls()
			{
				Il2CppClassPointerStore<DefaultControls.IFactoryControls>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "IFactoryControls");
				DefaultControls.IFactoryControls.NativeMethodInfoPtr_CreateGameObject_Public_Abstract_Virtual_New_GameObject_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls.IFactoryControls>.NativeClassPtr, 100663404);
			}

			// Token: 0x060000D6 RID: 214 RVA: 0x00003366 File Offset: 0x00001566
			public IFactoryControls(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040000A5 RID: 165
			private static readonly IntPtr NativeMethodInfoPtr_CreateGameObject_Public_Abstract_Virtual_New_GameObject_String_Il2CppReferenceArray_1_Type_0;
		}

		// Token: 0x02000011 RID: 17
		public class DefaultRuntimeFactory : Object
		{
			// Token: 0x060000D7 RID: 215 RVA: 0x00005D3C File Offset: 0x00003F3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 988128, XrefRangeEnd = 988132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual GameObject CreateGameObject(string name, Il2CppReferenceArray<Type> components = null)
			{
				if (components == null)
				{
					components = new Il2CppReferenceArray<Type>(0L);
				}
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(components);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.DefaultRuntimeFactory.NativeMethodInfoPtr_CreateGameObject_Public_Virtual_Final_New_GameObject_String_Il2CppReferenceArray_1_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}

			// Token: 0x060000D8 RID: 216 RVA: 0x00005DD8 File Offset: 0x00003FD8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DefaultRuntimeFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultControls.DefaultRuntimeFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultControls.DefaultRuntimeFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000D9 RID: 217 RVA: 0x00005E23 File Offset: 0x00004023
			public virtual GameObject CreateGameObject(string name, params Type[] components)
			{
				return this.CreateGameObject(name, new Il2CppReferenceArray<Type>(components));
			}

			// Token: 0x060000DA RID: 218 RVA: 0x00005E38 File Offset: 0x00004038
			// Note: this type is marked as 'beforefieldinit'.
			static DefaultRuntimeFactory()
			{
				Il2CppClassPointerStore<DefaultControls.DefaultRuntimeFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "DefaultRuntimeFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultControls.DefaultRuntimeFactory>.NativeClassPtr);
				DefaultControls.DefaultRuntimeFactory.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls.DefaultRuntimeFactory>.NativeClassPtr, "Default");
				DefaultControls.DefaultRuntimeFactory.NativeMethodInfoPtr_CreateGameObject_Public_Virtual_Final_New_GameObject_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls.DefaultRuntimeFactory>.NativeClassPtr, 100663405);
				DefaultControls.DefaultRuntimeFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultControls.DefaultRuntimeFactory>.NativeClassPtr, 100663406);
			}

			// Token: 0x060000DB RID: 219 RVA: 0x000025B8 File Offset: 0x000007B8
			public DefaultRuntimeFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060000DC RID: 220 RVA: 0x00005EA0 File Offset: 0x000040A0
			// (set) Token: 0x060000DD RID: 221 RVA: 0x00005ECB File Offset: 0x000040CB
			public unsafe static DefaultControls.IFactoryControls Default
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultControls.DefaultRuntimeFactory.NativeFieldInfoPtr_Default, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultControls.IFactoryControls>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultControls.DefaultRuntimeFactory.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000A6 RID: 166
			private static readonly IntPtr NativeFieldInfoPtr_Default;

			// Token: 0x040000A7 RID: 167
			private static readonly IntPtr NativeMethodInfoPtr_CreateGameObject_Public_Virtual_Final_New_GameObject_String_Il2CppReferenceArray_1_Type_0;

			// Token: 0x040000A8 RID: 168
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000012 RID: 18
		public sealed class Resources : ValueType
		{
			// Token: 0x060000DE RID: 222 RVA: 0x00005EE0 File Offset: 0x000040E0
			// Note: this type is marked as 'beforefieldinit'.
			static Resources()
			{
				Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultControls>.NativeClassPtr, "Resources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr);
				DefaultControls.Resources.NativeFieldInfoPtr_standard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr, "standard");
				DefaultControls.Resources.NativeFieldInfoPtr_background = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr, "background");
				DefaultControls.Resources.NativeFieldInfoPtr_inputField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr, "inputField");
				DefaultControls.Resources.NativeFieldInfoPtr_knob = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr, "knob");
				DefaultControls.Resources.NativeFieldInfoPtr_checkmark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr, "checkmark");
				DefaultControls.Resources.NativeFieldInfoPtr_dropdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr, "dropdown");
				DefaultControls.Resources.NativeFieldInfoPtr_mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr, "mask");
			}

			// Token: 0x060000DF RID: 223 RVA: 0x00005F97 File Offset: 0x00004197
			public Resources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000E0 RID: 224 RVA: 0x00005FA0 File Offset: 0x000041A0
			public Resources()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultControls.Resources>.NativeClassPtr))
			{
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005FB4 File Offset: 0x000041B4
			// (set) Token: 0x060000E2 RID: 226 RVA: 0x00005FE8 File Offset: 0x000041E8
			public unsafe Sprite standard
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_standard);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_standard), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006010 File Offset: 0x00004210
			// (set) Token: 0x060000E4 RID: 228 RVA: 0x00006044 File Offset: 0x00004244
			public unsafe Sprite background
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_background);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_background), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x060000E5 RID: 229 RVA: 0x0000606C File Offset: 0x0000426C
			// (set) Token: 0x060000E6 RID: 230 RVA: 0x000060A0 File Offset: 0x000042A0
			public unsafe Sprite inputField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_inputField);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_inputField), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x060000E7 RID: 231 RVA: 0x000060C8 File Offset: 0x000042C8
			// (set) Token: 0x060000E8 RID: 232 RVA: 0x000060FC File Offset: 0x000042FC
			public unsafe Sprite knob
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_knob);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_knob), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000042 RID: 66
			// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006124 File Offset: 0x00004324
			// (set) Token: 0x060000EA RID: 234 RVA: 0x00006158 File Offset: 0x00004358
			public unsafe Sprite checkmark
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_checkmark);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_checkmark), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000043 RID: 67
			// (get) Token: 0x060000EB RID: 235 RVA: 0x00006180 File Offset: 0x00004380
			// (set) Token: 0x060000EC RID: 236 RVA: 0x000061B4 File Offset: 0x000043B4
			public unsafe Sprite dropdown
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_dropdown);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_dropdown), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000044 RID: 68
			// (get) Token: 0x060000ED RID: 237 RVA: 0x000061DC File Offset: 0x000043DC
			// (set) Token: 0x060000EE RID: 238 RVA: 0x00006210 File Offset: 0x00004410
			public unsafe Sprite mask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_mask);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultControls.Resources.NativeFieldInfoPtr_mask), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000A9 RID: 169
			private static readonly IntPtr NativeFieldInfoPtr_standard;

			// Token: 0x040000AA RID: 170
			private static readonly IntPtr NativeFieldInfoPtr_background;

			// Token: 0x040000AB RID: 171
			private static readonly IntPtr NativeFieldInfoPtr_inputField;

			// Token: 0x040000AC RID: 172
			private static readonly IntPtr NativeFieldInfoPtr_knob;

			// Token: 0x040000AD RID: 173
			private static readonly IntPtr NativeFieldInfoPtr_checkmark;

			// Token: 0x040000AE RID: 174
			private static readonly IntPtr NativeFieldInfoPtr_dropdown;

			// Token: 0x040000AF RID: 175
			private static readonly IntPtr NativeFieldInfoPtr_mask;
		}
	}
}
