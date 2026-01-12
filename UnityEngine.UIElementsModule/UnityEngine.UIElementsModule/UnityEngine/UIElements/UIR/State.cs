using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000345 RID: 837
	public sealed class State : ValueType
	{
		// Token: 0x06002CB2 RID: 11442 RVA: 0x000D0904 File Offset: 0x000CEB04
		// Note: this type is marked as 'beforefieldinit'.
		static State()
		{
			Il2CppClassPointerStore<State>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "State");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<State>.NativeClassPtr);
			State.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<State>.NativeClassPtr, "material");
			State.NativeFieldInfoPtr_font = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<State>.NativeClassPtr, "font");
			State.NativeFieldInfoPtr_fontTexSDFScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<State>.NativeClassPtr, "fontTexSDFScale");
			State.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<State>.NativeClassPtr, "texture");
			State.NativeFieldInfoPtr_stencilRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<State>.NativeClassPtr, "stencilRef");
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x0000679C File Offset: 0x0000499C
		public State(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000D0998 File Offset: 0x000CEB98
		public State()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<State>.NativeClassPtr))
		{
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x000D09AC File Offset: 0x000CEBAC
		// (set) Token: 0x06002CB6 RID: 11446 RVA: 0x000D09E0 File Offset: 0x000CEBE0
		public unsafe Material material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06002CB7 RID: 11447 RVA: 0x000D0A08 File Offset: 0x000CEC08
		// (set) Token: 0x06002CB8 RID: 11448 RVA: 0x000D0A3C File Offset: 0x000CEC3C
		public unsafe Texture font
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_font);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_font), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x000D0A64 File Offset: 0x000CEC64
		// (set) Token: 0x06002CBA RID: 11450 RVA: 0x000D0A8C File Offset: 0x000CEC8C
		public unsafe float fontTexSDFScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_fontTexSDFScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_fontTexSDFScale)) = value;
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x000D0AB0 File Offset: 0x000CECB0
		// (set) Token: 0x06002CBC RID: 11452 RVA: 0x000D0AD8 File Offset: 0x000CECD8
		public unsafe TextureId texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_texture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_texture)) = value;
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06002CBD RID: 11453 RVA: 0x000D0AFC File Offset: 0x000CECFC
		// (set) Token: 0x06002CBE RID: 11454 RVA: 0x000D0B24 File Offset: 0x000CED24
		public unsafe int stencilRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_stencilRef);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(State.NativeFieldInfoPtr_stencilRef)) = value;
			}
		}

		// Token: 0x04001F2B RID: 7979
		private static readonly IntPtr NativeFieldInfoPtr_material;

		// Token: 0x04001F2C RID: 7980
		private static readonly IntPtr NativeFieldInfoPtr_font;

		// Token: 0x04001F2D RID: 7981
		private static readonly IntPtr NativeFieldInfoPtr_fontTexSDFScale;

		// Token: 0x04001F2E RID: 7982
		private static readonly IntPtr NativeFieldInfoPtr_texture;

		// Token: 0x04001F2F RID: 7983
		private static readonly IntPtr NativeFieldInfoPtr_stencilRef;
	}
}
