using System;
using ForieroEngine.MIDIUnified;
using ForieroEngine.Settings;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x0200001C RID: 28
public class MidiKeyboardInputBinding : Settings<MidiKeyboardInputBinding>
{
	// Token: 0x06000200 RID: 512 RVA: 0x0000AC24 File Offset: 0x00008E24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943123, XrefRangeEnd = 943126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiKeyboardInputBinding()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKeyboardInputBinding>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInputBinding.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000AC70 File Offset: 0x00008E70
	// Note: this type is marked as 'beforefieldinit'.
	static MidiKeyboardInputBinding()
	{
		Il2CppClassPointerStore<MidiKeyboardInputBinding>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiKeyboardInputBinding");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiKeyboardInputBinding>.NativeClassPtr);
		MidiKeyboardInputBinding.NativeFieldInfoPtr_keyBindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInputBinding>.NativeClassPtr, "keyBindings");
		MidiKeyboardInputBinding.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInputBinding>.NativeClassPtr, 100663510);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000ACC8 File Offset: 0x00008EC8
	public MidiKeyboardInputBinding(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x06000203 RID: 515 RVA: 0x0000ACD4 File Offset: 0x00008ED4
	// (set) Token: 0x06000204 RID: 516 RVA: 0x0000AD08 File Offset: 0x00008F08
	public unsafe MidiKeyboardInputBinding.KeyBindings keyBindings
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.NativeFieldInfoPtr_keyBindings);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiKeyboardInputBinding.KeyBindings>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.NativeFieldInfoPtr_keyBindings), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400015C RID: 348
	private static readonly IntPtr NativeFieldInfoPtr_keyBindings;

	// Token: 0x0400015D RID: 349
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0200001D RID: 29
	[Serializable]
	public class KeyBinding : global::Il2CppSystem.Object
	{
		// Token: 0x06000205 RID: 517 RVA: 0x0000AD30 File Offset: 0x00008F30
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyBinding()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBinding>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInputBinding.KeyBinding.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000AD7C File Offset: 0x00008F7C
		// Note: this type is marked as 'beforefieldinit'.
		static KeyBinding()
		{
			Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBinding>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiKeyboardInputBinding>.NativeClassPtr, "KeyBinding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBinding>.NativeClassPtr);
			MidiKeyboardInputBinding.KeyBinding.NativeFieldInfoPtr_keyCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBinding>.NativeClassPtr, "keyCode");
			MidiKeyboardInputBinding.KeyBinding.NativeFieldInfoPtr_toneEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBinding>.NativeClassPtr, "toneEnum");
			MidiKeyboardInputBinding.KeyBinding.NativeFieldInfoPtr_octaveShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBinding>.NativeClassPtr, "octaveShift");
			MidiKeyboardInputBinding.KeyBinding.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBinding>.NativeClassPtr, 100663511);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000024BB File Offset: 0x000006BB
		public KeyBinding(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000ADF8 File Offset: 0x00008FF8
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000AE20 File Offset: 0x00009020
		public unsafe KeyCode keyCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.KeyBinding.NativeFieldInfoPtr_keyCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.KeyBinding.NativeFieldInfoPtr_keyCode)) = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000AE44 File Offset: 0x00009044
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000AE6C File Offset: 0x0000906C
		public unsafe ToneEnum toneEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.KeyBinding.NativeFieldInfoPtr_toneEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.KeyBinding.NativeFieldInfoPtr_toneEnum)) = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000AE90 File Offset: 0x00009090
		// (set) Token: 0x0600020D RID: 525 RVA: 0x0000AEB8 File Offset: 0x000090B8
		public unsafe int octaveShift
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.KeyBinding.NativeFieldInfoPtr_octaveShift);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.KeyBinding.NativeFieldInfoPtr_octaveShift)) = value;
			}
		}

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeFieldInfoPtr_keyCode;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr_toneEnum;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr_octaveShift;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200001E RID: 30
	[Serializable]
	public class KeyBindings : global::Il2CppSystem.Object
	{
		// Token: 0x0600020E RID: 526 RVA: 0x0000AEDC File Offset: 0x000090DC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyBindings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBindings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiKeyboardInputBinding.KeyBindings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000AF28 File Offset: 0x00009128
		// Note: this type is marked as 'beforefieldinit'.
		static KeyBindings()
		{
			Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBindings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiKeyboardInputBinding>.NativeClassPtr, "KeyBindings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBindings>.NativeClassPtr);
			MidiKeyboardInputBinding.KeyBindings.NativeFieldInfoPtr_keyBindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBindings>.NativeClassPtr, "keyBindings");
			MidiKeyboardInputBinding.KeyBindings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiKeyboardInputBinding.KeyBindings>.NativeClassPtr, 100663512);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000024BB File Offset: 0x000006BB
		public KeyBindings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000AF7C File Offset: 0x0000917C
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000AFB0 File Offset: 0x000091B0
		public unsafe Il2CppReferenceArray<MidiKeyboardInputBinding.KeyBinding> keyBindings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.KeyBindings.NativeFieldInfoPtr_keyBindings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MidiKeyboardInputBinding.KeyBinding>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiKeyboardInputBinding.KeyBindings.NativeFieldInfoPtr_keyBindings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeFieldInfoPtr_keyBindings;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
