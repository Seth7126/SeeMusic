using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200013C RID: 316
	public class Foldout : BindableElement
	{
		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x00051850 File Offset: 0x0004FA50
		public unsafe override VisualElement contentContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Foldout.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x00051FDE File Offset: 0x000501DE
		// (set) Token: 0x06001056 RID: 4182 RVA: 0x000518B4 File Offset: 0x0004FAB4
		public unsafe string text
		{
			get
			{
				return this.m_Toggle.text;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 639689, RefRangeEnd = 639693, XrefRangeStart = 639672, XrefRangeEnd = 639689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Foldout.NativeMethodInfoPtr_set_text_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x00051910 File Offset: 0x0004FB10
		// (set) Token: 0x06001058 RID: 4184 RVA: 0x00051960 File Offset: 0x0004FB60
		public unsafe virtual bool value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Foldout.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 639705, RefRangeEnd = 639706, XrefRangeStart = 639693, XrefRangeEnd = 639705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Foldout.NativeMethodInfoPtr_set_value_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x000519B4 File Offset: 0x0004FBB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 639714, RefRangeEnd = 639717, XrefRangeStart = 639706, XrefRangeEnd = 639714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetValueWithoutNotify(bool newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Foldout.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x00051A08 File Offset: 0x0004FC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639717, XrefRangeEnd = 639721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnViewDataReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Foldout.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x00051A58 File Offset: 0x0004FC58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 639780, RefRangeEnd = 639781, XrefRangeStart = 639721, XrefRangeEnd = 639780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Foldout()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Foldout>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Foldout.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x00051AA4 File Offset: 0x0004FCA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639781, XrefRangeEnd = 639811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAttachToPanel(AttachToPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Foldout.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x00051B00 File Offset: 0x0004FD00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639811, XrefRangeEnd = 639864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __ctor_b__25_0(ChangeEvent<bool> evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Foldout.NativeMethodInfoPtr___ctor_b__25_0_Private_Void_ChangeEvent_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x00051B5C File Offset: 0x0004FD5C
		// Note: this type is marked as 'beforefieldinit'.
		static Foldout()
		{
			Il2CppClassPointerStore<Foldout>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Foldout");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Foldout>.NativeClassPtr);
			Foldout.NativeFieldInfoPtr_m_Toggle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "m_Toggle");
			Foldout.NativeFieldInfoPtr_m_Container = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "m_Container");
			Foldout.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "m_Value");
			Foldout.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "ussClassName");
			Foldout.NativeFieldInfoPtr_toggleUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "toggleUssClassName");
			Foldout.NativeFieldInfoPtr_contentUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "contentUssClassName");
			Foldout.NativeFieldInfoPtr_inputUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "inputUssClassName");
			Foldout.NativeFieldInfoPtr_checkmarkUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "checkmarkUssClassName");
			Foldout.NativeFieldInfoPtr_textUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "textUssClassName");
			Foldout.NativeFieldInfoPtr_ussFoldoutDepthClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "ussFoldoutDepthClassName");
			Foldout.NativeFieldInfoPtr_ussFoldoutMaxDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "ussFoldoutMaxDepth");
			Foldout.NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout>.NativeClassPtr, 100665292);
			Foldout.NativeMethodInfoPtr_set_text_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout>.NativeClassPtr, 100665293);
			Foldout.NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout>.NativeClassPtr, 100665294);
			Foldout.NativeMethodInfoPtr_set_value_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout>.NativeClassPtr, 100665295);
			Foldout.NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout>.NativeClassPtr, 100665296);
			Foldout.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout>.NativeClassPtr, 100665297);
			Foldout.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout>.NativeClassPtr, 100665298);
			Foldout.NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout>.NativeClassPtr, 100665299);
			Foldout.NativeMethodInfoPtr___ctor_b__25_0_Private_Void_ChangeEvent_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout>.NativeClassPtr, 100665301);
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x00030CEC File Offset: 0x0002EEEC
		public Foldout(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x00051D1C File Offset: 0x0004FF1C
		// (set) Token: 0x06001061 RID: 4193 RVA: 0x00051D50 File Offset: 0x0004FF50
		public unsafe Toggle m_Toggle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.NativeFieldInfoPtr_m_Toggle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Toggle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.NativeFieldInfoPtr_m_Toggle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x00051D78 File Offset: 0x0004FF78
		// (set) Token: 0x06001063 RID: 4195 RVA: 0x00051DAC File Offset: 0x0004FFAC
		public unsafe VisualElement m_Container
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.NativeFieldInfoPtr_m_Container);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.NativeFieldInfoPtr_m_Container), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00051DD4 File Offset: 0x0004FFD4
		// (set) Token: 0x06001065 RID: 4197 RVA: 0x00051DFC File Offset: 0x0004FFFC
		public unsafe bool m_Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.NativeFieldInfoPtr_m_Value);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.NativeFieldInfoPtr_m_Value)) = value;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x00051E20 File Offset: 0x00050020
		// (set) Token: 0x06001067 RID: 4199 RVA: 0x00051E40 File Offset: 0x00050040
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Foldout.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Foldout.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x00051E58 File Offset: 0x00050058
		// (set) Token: 0x06001069 RID: 4201 RVA: 0x00051E78 File Offset: 0x00050078
		public unsafe static string toggleUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Foldout.NativeFieldInfoPtr_toggleUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Foldout.NativeFieldInfoPtr_toggleUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x00051E90 File Offset: 0x00050090
		// (set) Token: 0x0600106B RID: 4203 RVA: 0x00051EB0 File Offset: 0x000500B0
		public unsafe static string contentUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Foldout.NativeFieldInfoPtr_contentUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Foldout.NativeFieldInfoPtr_contentUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x00051EC8 File Offset: 0x000500C8
		// (set) Token: 0x0600106D RID: 4205 RVA: 0x00051EE8 File Offset: 0x000500E8
		public unsafe static string inputUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Foldout.NativeFieldInfoPtr_inputUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Foldout.NativeFieldInfoPtr_inputUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x00051F00 File Offset: 0x00050100
		// (set) Token: 0x0600106F RID: 4207 RVA: 0x00051F20 File Offset: 0x00050120
		public unsafe static string checkmarkUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Foldout.NativeFieldInfoPtr_checkmarkUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Foldout.NativeFieldInfoPtr_checkmarkUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x00051F38 File Offset: 0x00050138
		// (set) Token: 0x06001071 RID: 4209 RVA: 0x00051F58 File Offset: 0x00050158
		public unsafe static string textUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Foldout.NativeFieldInfoPtr_textUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Foldout.NativeFieldInfoPtr_textUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x00051F70 File Offset: 0x00050170
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x00051F90 File Offset: 0x00050190
		public unsafe static string ussFoldoutDepthClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Foldout.NativeFieldInfoPtr_ussFoldoutDepthClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Foldout.NativeFieldInfoPtr_ussFoldoutDepthClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x00051FA8 File Offset: 0x000501A8
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x00051FC6 File Offset: 0x000501C6
		public unsafe static int ussFoldoutMaxDepth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Foldout.NativeFieldInfoPtr_ussFoldoutMaxDepth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Foldout.NativeFieldInfoPtr_ussFoldoutMaxDepth, (void*)(&value));
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x00051FD6 File Offset: 0x000501D6
		public Toggle toggle
		{
			get
			{
				return this.m_Toggle;
			}
		}

		// Token: 0x04000BB3 RID: 2995
		private static readonly IntPtr NativeFieldInfoPtr_m_Toggle;

		// Token: 0x04000BB4 RID: 2996
		private static readonly IntPtr NativeFieldInfoPtr_m_Container;

		// Token: 0x04000BB5 RID: 2997
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04000BB6 RID: 2998
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000BB7 RID: 2999
		private static readonly IntPtr NativeFieldInfoPtr_toggleUssClassName;

		// Token: 0x04000BB8 RID: 3000
		private static readonly IntPtr NativeFieldInfoPtr_contentUssClassName;

		// Token: 0x04000BB9 RID: 3001
		private static readonly IntPtr NativeFieldInfoPtr_inputUssClassName;

		// Token: 0x04000BBA RID: 3002
		private static readonly IntPtr NativeFieldInfoPtr_checkmarkUssClassName;

		// Token: 0x04000BBB RID: 3003
		private static readonly IntPtr NativeFieldInfoPtr_textUssClassName;

		// Token: 0x04000BBC RID: 3004
		private static readonly IntPtr NativeFieldInfoPtr_ussFoldoutDepthClassName;

		// Token: 0x04000BBD RID: 3005
		private static readonly IntPtr NativeFieldInfoPtr_ussFoldoutMaxDepth;

		// Token: 0x04000BBE RID: 3006
		private static readonly IntPtr NativeMethodInfoPtr_get_contentContainer_Public_Virtual_get_VisualElement_0;

		// Token: 0x04000BBF RID: 3007
		private static readonly IntPtr NativeMethodInfoPtr_set_text_Public_set_Void_String_0;

		// Token: 0x04000BC0 RID: 3008
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000BC1 RID: 3009
		private static readonly IntPtr NativeMethodInfoPtr_set_value_Public_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x04000BC2 RID: 3010
		private static readonly IntPtr NativeMethodInfoPtr_SetValueWithoutNotify_Public_Virtual_Final_New_Void_Boolean_0;

		// Token: 0x04000BC3 RID: 3011
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0;

		// Token: 0x04000BC4 RID: 3012
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000BC5 RID: 3013
		private static readonly IntPtr NativeMethodInfoPtr_OnAttachToPanel_Private_Void_AttachToPanelEvent_0;

		// Token: 0x04000BC6 RID: 3014
		private static readonly IntPtr NativeMethodInfoPtr___ctor_b__25_0_Private_Void_ChangeEvent_1_Boolean_0;

		// Token: 0x0200013D RID: 317
		public new class UxmlFactory : UxmlFactory<Foldout, Foldout.UxmlTraits>
		{
			// Token: 0x06001078 RID: 4216 RVA: 0x00051FEC File Offset: 0x000501EC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 639647, RefRangeEnd = 639648, XrefRangeStart = 639644, XrefRangeEnd = 639647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Foldout.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Foldout.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001079 RID: 4217 RVA: 0x00052037 File Offset: 0x00050237
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<Foldout.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Foldout.UxmlFactory>.NativeClassPtr);
				Foldout.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout.UxmlFactory>.NativeClassPtr, 100665302);
			}

			// Token: 0x0600107A RID: 4218 RVA: 0x0005206B File Offset: 0x0005026B
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000BC7 RID: 3015
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200013E RID: 318
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x0600107B RID: 4219 RVA: 0x00052074 File Offset: 0x00050274
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639648, XrefRangeEnd = 639653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Foldout.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600107C RID: 4220 RVA: 0x00052110 File Offset: 0x00050310
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 639653, XrefRangeEnd = 639672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Foldout.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Foldout.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600107D RID: 4221 RVA: 0x0005215C File Offset: 0x0005035C
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<Foldout.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Foldout>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Foldout.UxmlTraits>.NativeClassPtr);
				Foldout.UxmlTraits.NativeFieldInfoPtr_m_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout.UxmlTraits>.NativeClassPtr, "m_Text");
				Foldout.UxmlTraits.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Foldout.UxmlTraits>.NativeClassPtr, "m_Value");
				Foldout.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout.UxmlTraits>.NativeClassPtr, 100665303);
				Foldout.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Foldout.UxmlTraits>.NativeClassPtr, 100665304);
			}

			// Token: 0x0600107E RID: 4222 RVA: 0x000310C3 File Offset: 0x0002F2C3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004D1 RID: 1233
			// (get) Token: 0x0600107F RID: 4223 RVA: 0x000521D8 File Offset: 0x000503D8
			// (set) Token: 0x06001080 RID: 4224 RVA: 0x0005220C File Offset: 0x0005040C
			public unsafe UxmlStringAttributeDescription m_Text
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.UxmlTraits.NativeFieldInfoPtr_m_Text);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.UxmlTraits.NativeFieldInfoPtr_m_Text), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004D2 RID: 1234
			// (get) Token: 0x06001081 RID: 4225 RVA: 0x00052234 File Offset: 0x00050434
			// (set) Token: 0x06001082 RID: 4226 RVA: 0x00052268 File Offset: 0x00050468
			public unsafe UxmlBoolAttributeDescription m_Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.UxmlTraits.NativeFieldInfoPtr_m_Value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Foldout.UxmlTraits.NativeFieldInfoPtr_m_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000BC8 RID: 3016
			private static readonly IntPtr NativeFieldInfoPtr_m_Text;

			// Token: 0x04000BC9 RID: 3017
			private static readonly IntPtr NativeFieldInfoPtr_m_Value;

			// Token: 0x04000BCA RID: 3018
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000BCB RID: 3019
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
