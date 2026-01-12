using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine.VFX
{
	// Token: 0x0200003B RID: 59
	public class VisualEffectAsset : VisualEffectObject
	{
		// Token: 0x0600011F RID: 287 RVA: 0x00004DD4 File Offset: 0x00002FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualEffectAsset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualEffectAsset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualEffectAsset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00004E20 File Offset: 0x00003020
		// Note: this type is marked as 'beforefieldinit'.
		static VisualEffectAsset()
		{
			Il2CppClassPointerStore<VisualEffectAsset>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VFXModule.dll", "UnityEngine.VFX", "VisualEffectAsset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualEffectAsset>.NativeClassPtr);
			VisualEffectAsset.NativeFieldInfoPtr_PlayEventName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectAsset>.NativeClassPtr, "PlayEventName");
			VisualEffectAsset.NativeFieldInfoPtr_StopEventName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectAsset>.NativeClassPtr, "StopEventName");
			VisualEffectAsset.NativeFieldInfoPtr_PlayEventID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectAsset>.NativeClassPtr, "PlayEventID");
			VisualEffectAsset.NativeFieldInfoPtr_StopEventID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualEffectAsset>.NativeClassPtr, "StopEventID");
			VisualEffectAsset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualEffectAsset>.NativeClassPtr, 100663362);
			VisualEffectAsset.GetTextureDimensionDelegateField = IL2CPP.ResolveICall<VisualEffectAsset.GetTextureDimensionDelegate>("UnityEngine.VFX.VisualEffectAsset::GetTextureDimension");
			VisualEffectAsset.GetEventsDelegateField = IL2CPP.ResolveICall<VisualEffectAsset.GetEventsDelegate>("UnityEngine.VFX.VisualEffectAsset::GetEvents");
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00004ED2 File Offset: 0x000030D2
		public VisualEffectAsset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00004EDC File Offset: 0x000030DC
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00004EFC File Offset: 0x000030FC
		public unsafe static string PlayEventName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualEffectAsset.NativeFieldInfoPtr_PlayEventName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualEffectAsset.NativeFieldInfoPtr_PlayEventName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00004F14 File Offset: 0x00003114
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00004F34 File Offset: 0x00003134
		public unsafe static string StopEventName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VisualEffectAsset.NativeFieldInfoPtr_StopEventName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualEffectAsset.NativeFieldInfoPtr_StopEventName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00004F4C File Offset: 0x0000314C
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00004F6A File Offset: 0x0000316A
		public unsafe static int PlayEventID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(VisualEffectAsset.NativeFieldInfoPtr_PlayEventID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualEffectAsset.NativeFieldInfoPtr_PlayEventID, (void*)(&value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00004F7C File Offset: 0x0000317C
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00004F9A File Offset: 0x0000319A
		public unsafe static int StopEventID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(VisualEffectAsset.NativeFieldInfoPtr_StopEventID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VisualEffectAsset.NativeFieldInfoPtr_StopEventID, (void*)(&value));
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00004FAA File Offset: 0x000031AA
		public TextureDimension GetTextureDimension(int nameID)
		{
			return VisualEffectAsset.GetTextureDimensionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00004FC0 File Offset: 0x000031C0
		public void GetEvents(List<string> names)
		{
			VisualEffectAsset.GetEventsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(names));
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00004FDC File Offset: 0x000031DC
		public TextureDimension GetTextureDimension(string name)
		{
			return this.GetTextureDimension(Shader.PropertyToID(name));
		}

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeFieldInfoPtr_PlayEventName;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeFieldInfoPtr_StopEventName;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr_PlayEventID;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeFieldInfoPtr_StopEventID;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000088 RID: 136
		private static readonly VisualEffectAsset.GetTextureDimensionDelegate GetTextureDimensionDelegateField;

		// Token: 0x04000089 RID: 137
		private static readonly VisualEffectAsset.GetEventsDelegate GetEventsDelegateField;

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x0600012E RID: 302
		private delegate TextureDimension GetTextureDimensionDelegate(IntPtr @this, int nameID);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x06000130 RID: 304
		private delegate void GetEventsDelegate(IntPtr @this, IntPtr names);
	}
}
