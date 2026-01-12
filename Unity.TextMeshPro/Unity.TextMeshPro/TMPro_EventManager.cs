using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000011 RID: 17
	public static class TMPro_EventManager : global::Il2CppSystem.Object
	{
		// Token: 0x060001F9 RID: 505 RVA: 0x0000B65C File Offset: 0x0000985C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 906941, XrefRangeEnd = 906949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_MATERIAL_PROPERTY_CHANGED(bool isChanged, Material mat)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isChanged;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mat);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_MATERIAL_PROPERTY_CHANGED_Public_Static_Void_Boolean_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000B6BC File Offset: 0x000098BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 906949, XrefRangeEnd = 906957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_FONT_PROPERTY_CHANGED(bool isChanged, global::UnityEngine.Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isChanged;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_FONT_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000B71C File Offset: 0x0000991C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 906957, XrefRangeEnd = 906965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_SPRITE_ASSET_PROPERTY_CHANGED(bool isChanged, global::UnityEngine.Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isChanged;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_SPRITE_ASSET_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000B77C File Offset: 0x0000997C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 906965, XrefRangeEnd = 906973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_TEXTMESHPRO_PROPERTY_CHANGED(bool isChanged, global::UnityEngine.Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isChanged;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_TEXTMESHPRO_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000B7DC File Offset: 0x000099DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 906973, XrefRangeEnd = 906980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_DRAG_AND_DROP_MATERIAL_CHANGED(GameObject sender, Material currentMaterial, Material newMaterial)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currentMaterial);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newMaterial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_DRAG_AND_DROP_MATERIAL_CHANGED_Public_Static_Void_GameObject_Material_Material_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000B858 File Offset: 0x00009A58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 906980, XrefRangeEnd = 906988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_TEXT_STYLE_PROPERTY_CHANGED(bool isChanged)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isChanged;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_TEXT_STYLE_PROPERTY_CHANGED_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000B8A0 File Offset: 0x00009AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 906988, XrefRangeEnd = 906996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_COLOR_GRADIENT_PROPERTY_CHANGED(global::UnityEngine.Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_COLOR_GRADIENT_PROPERTY_CHANGED_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000B8EC File Offset: 0x00009AEC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 907004, RefRangeEnd = 907008, XrefRangeStart = 906996, XrefRangeEnd = 907004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_TEXT_CHANGED(global::UnityEngine.Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_TEXT_CHANGED_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000B938 File Offset: 0x00009B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907008, XrefRangeEnd = 907111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_TMP_SETTINGS_CHANGED()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_TMP_SETTINGS_CHANGED_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000B96C File Offset: 0x00009B6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907111, XrefRangeEnd = 907117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_RESOURCES_LOADED()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_RESOURCES_LOADED_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907117, XrefRangeEnd = 907125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_TEXTMESHPRO_UGUI_PROPERTY_CHANGED(bool isChanged, global::UnityEngine.Object obj)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isChanged;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_TEXTMESHPRO_UGUI_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000BA00 File Offset: 0x00009C00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 907125, XrefRangeEnd = 907133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ON_COMPUTE_DT_EVENT(global::Il2CppSystem.Object Sender, Compute_DT_EventArgs e)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(Sender);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TMPro_EventManager.NativeMethodInfoPtr_ON_COMPUTE_DT_EVENT_Public_Static_Void_Object_Compute_DT_EventArgs_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000BA64 File Offset: 0x00009C64
		// Note: this type is marked as 'beforefieldinit'.
		static TMPro_EventManager()
		{
			Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.TextMeshPro.dll", "TMPro", "TMPro_EventManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr);
			TMPro_EventManager.NativeFieldInfoPtr_COMPUTE_DT_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "COMPUTE_DT_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_MATERIAL_PROPERTY_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "MATERIAL_PROPERTY_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_FONT_PROPERTY_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "FONT_PROPERTY_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_SPRITE_ASSET_PROPERTY_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "SPRITE_ASSET_PROPERTY_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_TEXTMESHPRO_PROPERTY_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "TEXTMESHPRO_PROPERTY_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_DRAG_AND_DROP_MATERIAL_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "DRAG_AND_DROP_MATERIAL_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_TEXT_STYLE_PROPERTY_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "TEXT_STYLE_PROPERTY_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_COLOR_GRADIENT_PROPERTY_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "COLOR_GRADIENT_PROPERTY_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_TMP_SETTINGS_PROPERTY_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "TMP_SETTINGS_PROPERTY_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_RESOURCE_LOAD_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "RESOURCE_LOAD_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_TEXTMESHPRO_UGUI_PROPERTY_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "TEXTMESHPRO_UGUI_PROPERTY_EVENT");
			TMPro_EventManager.NativeFieldInfoPtr_TEXT_CHANGED_EVENT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, "TEXT_CHANGED_EVENT");
			TMPro_EventManager.NativeMethodInfoPtr_ON_MATERIAL_PROPERTY_CHANGED_Public_Static_Void_Boolean_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663536);
			TMPro_EventManager.NativeMethodInfoPtr_ON_FONT_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663537);
			TMPro_EventManager.NativeMethodInfoPtr_ON_SPRITE_ASSET_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663538);
			TMPro_EventManager.NativeMethodInfoPtr_ON_TEXTMESHPRO_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663539);
			TMPro_EventManager.NativeMethodInfoPtr_ON_DRAG_AND_DROP_MATERIAL_CHANGED_Public_Static_Void_GameObject_Material_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663540);
			TMPro_EventManager.NativeMethodInfoPtr_ON_TEXT_STYLE_PROPERTY_CHANGED_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663541);
			TMPro_EventManager.NativeMethodInfoPtr_ON_COLOR_GRADIENT_PROPERTY_CHANGED_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663542);
			TMPro_EventManager.NativeMethodInfoPtr_ON_TEXT_CHANGED_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663543);
			TMPro_EventManager.NativeMethodInfoPtr_ON_TMP_SETTINGS_CHANGED_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663544);
			TMPro_EventManager.NativeMethodInfoPtr_ON_RESOURCES_LOADED_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663545);
			TMPro_EventManager.NativeMethodInfoPtr_ON_TEXTMESHPRO_UGUI_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663546);
			TMPro_EventManager.NativeMethodInfoPtr_ON_COMPUTE_DT_EVENT_Public_Static_Void_Object_Compute_DT_EventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TMPro_EventManager>.NativeClassPtr, 100663547);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00002240 File Offset: 0x00000440
		public TMPro_EventManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0000BC74 File Offset: 0x00009E74
		// (set) Token: 0x06000208 RID: 520 RVA: 0x0000BC9F File Offset: 0x00009E9F
		public unsafe static FastAction<global::Il2CppSystem.Object, Compute_DT_EventArgs> COMPUTE_DT_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_COMPUTE_DT_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<global::Il2CppSystem.Object, Compute_DT_EventArgs>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_COMPUTE_DT_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000BCB4 File Offset: 0x00009EB4
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000BCDF File Offset: 0x00009EDF
		public unsafe static FastAction<bool, Material> MATERIAL_PROPERTY_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_MATERIAL_PROPERTY_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<bool, Material>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_MATERIAL_PROPERTY_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000BCF4 File Offset: 0x00009EF4
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000BD1F File Offset: 0x00009F1F
		public unsafe static FastAction<bool, global::UnityEngine.Object> FONT_PROPERTY_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_FONT_PROPERTY_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<bool, global::UnityEngine.Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_FONT_PROPERTY_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000BD34 File Offset: 0x00009F34
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000BD5F File Offset: 0x00009F5F
		public unsafe static FastAction<bool, global::UnityEngine.Object> SPRITE_ASSET_PROPERTY_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_SPRITE_ASSET_PROPERTY_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<bool, global::UnityEngine.Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_SPRITE_ASSET_PROPERTY_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000BD74 File Offset: 0x00009F74
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000BD9F File Offset: 0x00009F9F
		public unsafe static FastAction<bool, global::UnityEngine.Object> TEXTMESHPRO_PROPERTY_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_TEXTMESHPRO_PROPERTY_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<bool, global::UnityEngine.Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_TEXTMESHPRO_PROPERTY_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000BDB4 File Offset: 0x00009FB4
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000BDDF File Offset: 0x00009FDF
		public unsafe static FastAction<GameObject, Material, Material> DRAG_AND_DROP_MATERIAL_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_DRAG_AND_DROP_MATERIAL_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<GameObject, Material, Material>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_DRAG_AND_DROP_MATERIAL_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000BDF4 File Offset: 0x00009FF4
		// (set) Token: 0x06000214 RID: 532 RVA: 0x0000BE1F File Offset: 0x0000A01F
		public unsafe static FastAction<bool> TEXT_STYLE_PROPERTY_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_TEXT_STYLE_PROPERTY_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_TEXT_STYLE_PROPERTY_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000BE34 File Offset: 0x0000A034
		// (set) Token: 0x06000216 RID: 534 RVA: 0x0000BE5F File Offset: 0x0000A05F
		public unsafe static FastAction<global::UnityEngine.Object> COLOR_GRADIENT_PROPERTY_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_COLOR_GRADIENT_PROPERTY_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<global::UnityEngine.Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_COLOR_GRADIENT_PROPERTY_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000BE74 File Offset: 0x0000A074
		// (set) Token: 0x06000218 RID: 536 RVA: 0x0000BE9F File Offset: 0x0000A09F
		public unsafe static FastAction TMP_SETTINGS_PROPERTY_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_TMP_SETTINGS_PROPERTY_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_TMP_SETTINGS_PROPERTY_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000219 RID: 537 RVA: 0x0000BEB4 File Offset: 0x0000A0B4
		// (set) Token: 0x0600021A RID: 538 RVA: 0x0000BEDF File Offset: 0x0000A0DF
		public unsafe static FastAction RESOURCE_LOAD_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_RESOURCE_LOAD_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_RESOURCE_LOAD_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000BEF4 File Offset: 0x0000A0F4
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0000BF1F File Offset: 0x0000A11F
		public unsafe static FastAction<bool, global::UnityEngine.Object> TEXTMESHPRO_UGUI_PROPERTY_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_TEXTMESHPRO_UGUI_PROPERTY_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<bool, global::UnityEngine.Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_TEXTMESHPRO_UGUI_PROPERTY_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000BF34 File Offset: 0x0000A134
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000BF5F File Offset: 0x0000A15F
		public unsafe static FastAction<global::UnityEngine.Object> TEXT_CHANGED_EVENT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TMPro_EventManager.NativeFieldInfoPtr_TEXT_CHANGED_EVENT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FastAction<global::UnityEngine.Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TMPro_EventManager.NativeFieldInfoPtr_TEXT_CHANGED_EVENT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeFieldInfoPtr_COMPUTE_DT_EVENT;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeFieldInfoPtr_MATERIAL_PROPERTY_EVENT;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeFieldInfoPtr_FONT_PROPERTY_EVENT;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeFieldInfoPtr_SPRITE_ASSET_PROPERTY_EVENT;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeFieldInfoPtr_TEXTMESHPRO_PROPERTY_EVENT;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeFieldInfoPtr_DRAG_AND_DROP_MATERIAL_EVENT;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeFieldInfoPtr_TEXT_STYLE_PROPERTY_EVENT;

		// Token: 0x0400017A RID: 378
		private static readonly IntPtr NativeFieldInfoPtr_COLOR_GRADIENT_PROPERTY_EVENT;

		// Token: 0x0400017B RID: 379
		private static readonly IntPtr NativeFieldInfoPtr_TMP_SETTINGS_PROPERTY_EVENT;

		// Token: 0x0400017C RID: 380
		private static readonly IntPtr NativeFieldInfoPtr_RESOURCE_LOAD_EVENT;

		// Token: 0x0400017D RID: 381
		private static readonly IntPtr NativeFieldInfoPtr_TEXTMESHPRO_UGUI_PROPERTY_EVENT;

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeFieldInfoPtr_TEXT_CHANGED_EVENT;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeMethodInfoPtr_ON_MATERIAL_PROPERTY_CHANGED_Public_Static_Void_Boolean_Material_0;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeMethodInfoPtr_ON_FONT_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_ON_SPRITE_ASSET_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_ON_TEXTMESHPRO_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr_ON_DRAG_AND_DROP_MATERIAL_CHANGED_Public_Static_Void_GameObject_Material_Material_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_ON_TEXT_STYLE_PROPERTY_CHANGED_Public_Static_Void_Boolean_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_ON_COLOR_GRADIENT_PROPERTY_CHANGED_Public_Static_Void_Object_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_ON_TEXT_CHANGED_Public_Static_Void_Object_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_ON_TMP_SETTINGS_CHANGED_Public_Static_Void_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_ON_RESOURCES_LOADED_Public_Static_Void_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_ON_TEXTMESHPRO_UGUI_PROPERTY_CHANGED_Public_Static_Void_Boolean_Object_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_ON_COMPUTE_DT_EVENT_Public_Static_Void_Object_Compute_DT_EventArgs_0;
	}
}
