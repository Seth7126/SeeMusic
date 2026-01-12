using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000147 RID: 327
	public class HelpBox : VisualElement
	{
		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x000543C8 File Offset: 0x000525C8
		// (set) Token: 0x060010EC RID: 4332 RVA: 0x00053D8C File Offset: 0x00051F8C
		public unsafe string text
		{
			get
			{
				return this.m_Label.text;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640477, XrefRangeEnd = 640478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelpBox.NativeMethodInfoPtr_set_text_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x000543E8 File Offset: 0x000525E8
		// (set) Token: 0x060010ED RID: 4333 RVA: 0x00053DE8 File Offset: 0x00051FE8
		public unsafe HelpBoxMessageType messageType
		{
			get
			{
				return this.m_HelpBoxMessageType;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640478, XrefRangeEnd = 640479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelpBox.NativeMethodInfoPtr_set_messageType_Public_set_Void_HelpBoxMessageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x00053E3C File Offset: 0x0005203C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640479, XrefRangeEnd = 640506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HelpBox()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HelpBox>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelpBox.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00053E88 File Offset: 0x00052088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640506, XrefRangeEnd = 640531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HelpBox(string text, HelpBoxMessageType messageType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HelpBox>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref messageType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelpBox.NativeMethodInfoPtr__ctor_Public_Void_String_HelpBoxMessageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x00053F00 File Offset: 0x00052100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640531, XrefRangeEnd = 640532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetIconClass(HelpBoxMessageType messageType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref messageType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelpBox.NativeMethodInfoPtr_GetIconClass_Private_String_HelpBoxMessageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x00053F60 File Offset: 0x00052160
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 640551, RefRangeEnd = 640555, XrefRangeStart = 640532, XrefRangeEnd = 640551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateIcon(HelpBoxMessageType messageType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref messageType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelpBox.NativeMethodInfoPtr_UpdateIcon_Private_Void_HelpBoxMessageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x00053FB4 File Offset: 0x000521B4
		// Note: this type is marked as 'beforefieldinit'.
		static HelpBox()
		{
			Il2CppClassPointerStore<HelpBox>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "HelpBox");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HelpBox>.NativeClassPtr);
			HelpBox.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "ussClassName");
			HelpBox.NativeFieldInfoPtr_labelUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "labelUssClassName");
			HelpBox.NativeFieldInfoPtr_iconUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "iconUssClassName");
			HelpBox.NativeFieldInfoPtr_iconInfoUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "iconInfoUssClassName");
			HelpBox.NativeFieldInfoPtr_iconwarningUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "iconwarningUssClassName");
			HelpBox.NativeFieldInfoPtr_iconErrorUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "iconErrorUssClassName");
			HelpBox.NativeFieldInfoPtr_m_HelpBoxMessageType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "m_HelpBoxMessageType");
			HelpBox.NativeFieldInfoPtr_m_Icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "m_Icon");
			HelpBox.NativeFieldInfoPtr_m_IconClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "m_IconClass");
			HelpBox.NativeFieldInfoPtr_m_Label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "m_Label");
			HelpBox.NativeMethodInfoPtr_set_text_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, 100665340);
			HelpBox.NativeMethodInfoPtr_set_messageType_Public_set_Void_HelpBoxMessageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, 100665341);
			HelpBox.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, 100665342);
			HelpBox.NativeMethodInfoPtr__ctor_Public_Void_String_HelpBoxMessageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, 100665343);
			HelpBox.NativeMethodInfoPtr_GetIconClass_Private_String_HelpBoxMessageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, 100665344);
			HelpBox.NativeMethodInfoPtr_UpdateIcon_Private_Void_HelpBoxMessageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, 100665345);
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x00003CDC File Offset: 0x00001EDC
		public HelpBox(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x00054124 File Offset: 0x00052324
		// (set) Token: 0x060010F5 RID: 4341 RVA: 0x00054144 File Offset: 0x00052344
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HelpBox.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelpBox.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x0005415C File Offset: 0x0005235C
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x0005417C File Offset: 0x0005237C
		public unsafe static string labelUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HelpBox.NativeFieldInfoPtr_labelUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelpBox.NativeFieldInfoPtr_labelUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x00054194 File Offset: 0x00052394
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x000541B4 File Offset: 0x000523B4
		public unsafe static string iconUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HelpBox.NativeFieldInfoPtr_iconUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelpBox.NativeFieldInfoPtr_iconUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x000541CC File Offset: 0x000523CC
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x000541EC File Offset: 0x000523EC
		public unsafe static string iconInfoUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HelpBox.NativeFieldInfoPtr_iconInfoUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelpBox.NativeFieldInfoPtr_iconInfoUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x00054204 File Offset: 0x00052404
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x00054224 File Offset: 0x00052424
		public unsafe static string iconwarningUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HelpBox.NativeFieldInfoPtr_iconwarningUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelpBox.NativeFieldInfoPtr_iconwarningUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0005423C File Offset: 0x0005243C
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x0005425C File Offset: 0x0005245C
		public unsafe static string iconErrorUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HelpBox.NativeFieldInfoPtr_iconErrorUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelpBox.NativeFieldInfoPtr_iconErrorUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x00054274 File Offset: 0x00052474
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x0005429C File Offset: 0x0005249C
		public unsafe HelpBoxMessageType m_HelpBoxMessageType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.NativeFieldInfoPtr_m_HelpBoxMessageType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.NativeFieldInfoPtr_m_HelpBoxMessageType)) = value;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x000542C0 File Offset: 0x000524C0
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x000542F4 File Offset: 0x000524F4
		public unsafe VisualElement m_Icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.NativeFieldInfoPtr_m_Icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.NativeFieldInfoPtr_m_Icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0005431C File Offset: 0x0005251C
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x00054345 File Offset: 0x00052545
		public unsafe string m_IconClass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.NativeFieldInfoPtr_m_IconClass);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.NativeFieldInfoPtr_m_IconClass), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0005436C File Offset: 0x0005256C
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x000543A0 File Offset: 0x000525A0
		public unsafe Label m_Label
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.NativeFieldInfoPtr_m_Label);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Label>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.NativeFieldInfoPtr_m_Label), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C0C RID: 3084
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000C0D RID: 3085
		private static readonly IntPtr NativeFieldInfoPtr_labelUssClassName;

		// Token: 0x04000C0E RID: 3086
		private static readonly IntPtr NativeFieldInfoPtr_iconUssClassName;

		// Token: 0x04000C0F RID: 3087
		private static readonly IntPtr NativeFieldInfoPtr_iconInfoUssClassName;

		// Token: 0x04000C10 RID: 3088
		private static readonly IntPtr NativeFieldInfoPtr_iconwarningUssClassName;

		// Token: 0x04000C11 RID: 3089
		private static readonly IntPtr NativeFieldInfoPtr_iconErrorUssClassName;

		// Token: 0x04000C12 RID: 3090
		private static readonly IntPtr NativeFieldInfoPtr_m_HelpBoxMessageType;

		// Token: 0x04000C13 RID: 3091
		private static readonly IntPtr NativeFieldInfoPtr_m_Icon;

		// Token: 0x04000C14 RID: 3092
		private static readonly IntPtr NativeFieldInfoPtr_m_IconClass;

		// Token: 0x04000C15 RID: 3093
		private static readonly IntPtr NativeFieldInfoPtr_m_Label;

		// Token: 0x04000C16 RID: 3094
		private static readonly IntPtr NativeMethodInfoPtr_set_text_Public_set_Void_String_0;

		// Token: 0x04000C17 RID: 3095
		private static readonly IntPtr NativeMethodInfoPtr_set_messageType_Public_set_Void_HelpBoxMessageType_0;

		// Token: 0x04000C18 RID: 3096
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000C19 RID: 3097
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_HelpBoxMessageType_0;

		// Token: 0x04000C1A RID: 3098
		private static readonly IntPtr NativeMethodInfoPtr_GetIconClass_Private_String_HelpBoxMessageType_0;

		// Token: 0x04000C1B RID: 3099
		private static readonly IntPtr NativeMethodInfoPtr_UpdateIcon_Private_Void_HelpBoxMessageType_0;

		// Token: 0x02000148 RID: 328
		public new class UxmlFactory : UxmlFactory<HelpBox, HelpBox.UxmlTraits>
		{
			// Token: 0x0600110A RID: 4362 RVA: 0x00054400 File Offset: 0x00052600
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 640450, RefRangeEnd = 640451, XrefRangeStart = 640447, XrefRangeEnd = 640450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HelpBox.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelpBox.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600110B RID: 4363 RVA: 0x0005444B File Offset: 0x0005264B
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<HelpBox.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HelpBox.UxmlFactory>.NativeClassPtr);
				HelpBox.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpBox.UxmlFactory>.NativeClassPtr, 100665347);
			}

			// Token: 0x0600110C RID: 4364 RVA: 0x0005447F File Offset: 0x0005267F
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C1C RID: 3100
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000149 RID: 329
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x0600110D RID: 4365 RVA: 0x00054488 File Offset: 0x00052688
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640451, XrefRangeEnd = 640456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HelpBox.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600110E RID: 4366 RVA: 0x00054524 File Offset: 0x00052724
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640456, XrefRangeEnd = 640477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HelpBox.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelpBox.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600110F RID: 4367 RVA: 0x00054570 File Offset: 0x00052770
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<HelpBox.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HelpBox>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HelpBox.UxmlTraits>.NativeClassPtr);
				HelpBox.UxmlTraits.NativeFieldInfoPtr_m_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox.UxmlTraits>.NativeClassPtr, "m_Text");
				HelpBox.UxmlTraits.NativeFieldInfoPtr_m_MessageType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelpBox.UxmlTraits>.NativeClassPtr, "m_MessageType");
				HelpBox.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpBox.UxmlTraits>.NativeClassPtr, 100665348);
				HelpBox.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelpBox.UxmlTraits>.NativeClassPtr, 100665349);
			}

			// Token: 0x06001110 RID: 4368 RVA: 0x00003F6B File Offset: 0x0000216B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004FD RID: 1277
			// (get) Token: 0x06001111 RID: 4369 RVA: 0x000545EC File Offset: 0x000527EC
			// (set) Token: 0x06001112 RID: 4370 RVA: 0x00054620 File Offset: 0x00052820
			public unsafe UxmlStringAttributeDescription m_Text
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.UxmlTraits.NativeFieldInfoPtr_m_Text);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.UxmlTraits.NativeFieldInfoPtr_m_Text), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004FE RID: 1278
			// (get) Token: 0x06001113 RID: 4371 RVA: 0x00054648 File Offset: 0x00052848
			// (set) Token: 0x06001114 RID: 4372 RVA: 0x0005467C File Offset: 0x0005287C
			public unsafe UxmlEnumAttributeDescription<HelpBoxMessageType> m_MessageType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.UxmlTraits.NativeFieldInfoPtr_m_MessageType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<HelpBoxMessageType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelpBox.UxmlTraits.NativeFieldInfoPtr_m_MessageType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000C1D RID: 3101
			private static readonly IntPtr NativeFieldInfoPtr_m_Text;

			// Token: 0x04000C1E RID: 3102
			private static readonly IntPtr NativeFieldInfoPtr_m_MessageType;

			// Token: 0x04000C1F RID: 3103
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000C20 RID: 3104
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
