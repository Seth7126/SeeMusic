using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

// Token: 0x02000069 RID: 105
public class MidiInstruments : MonoBehaviour
{
	// Token: 0x06000A8F RID: 2703 RVA: 0x00030A3C File Offset: 0x0002EC3C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949340, XrefRangeEnd = 949345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetInstruments()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments.NativeMethodInfoPtr_SetInstruments_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x00030A80 File Offset: 0x0002EC80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949345, XrefRangeEnd = 949349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A91 RID: 2705 RVA: 0x00030AC4 File Offset: 0x0002ECC4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949349, XrefRangeEnd = 949354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe IEnumerator Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments.NativeMethodInfoPtr_Start_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
	}

	// Token: 0x06000A92 RID: 2706 RVA: 0x00030B1C File Offset: 0x0002ED1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949354, XrefRangeEnd = 949362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiInstruments()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A93 RID: 2707 RVA: 0x00030B68 File Offset: 0x0002ED68
	// Note: this type is marked as 'beforefieldinit'.
	static MidiInstruments()
	{
		Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiInstruments");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr);
		MidiInstruments.NativeFieldInfoPtr_ignoreProgramMessages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr, "ignoreProgramMessages");
		MidiInstruments.NativeFieldInfoPtr_instruments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr, "instruments");
		MidiInstruments.NativeMethodInfoPtr_SetInstruments_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr, 100664415);
		MidiInstruments.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr, 100664416);
		MidiInstruments.NativeMethodInfoPtr_Start_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr, 100664417);
		MidiInstruments.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr, 100664418);
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x00002160 File Offset: 0x00000360
	public MidiInstruments(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000361 RID: 865
	// (get) Token: 0x06000A95 RID: 2709 RVA: 0x00030C10 File Offset: 0x0002EE10
	// (set) Token: 0x06000A96 RID: 2710 RVA: 0x00030C38 File Offset: 0x0002EE38
	public unsafe bool ignoreProgramMessages
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments.NativeFieldInfoPtr_ignoreProgramMessages);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments.NativeFieldInfoPtr_ignoreProgramMessages)) = value;
		}
	}

	// Token: 0x17000362 RID: 866
	// (get) Token: 0x06000A97 RID: 2711 RVA: 0x00030C5C File Offset: 0x0002EE5C
	// (set) Token: 0x06000A98 RID: 2712 RVA: 0x00030C90 File Offset: 0x0002EE90
	public unsafe Il2CppStructArray<ProgramEnum> instruments
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments.NativeFieldInfoPtr_instruments);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ProgramEnum>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments.NativeFieldInfoPtr_instruments), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000747 RID: 1863
	private static readonly IntPtr NativeFieldInfoPtr_ignoreProgramMessages;

	// Token: 0x04000748 RID: 1864
	private static readonly IntPtr NativeFieldInfoPtr_instruments;

	// Token: 0x04000749 RID: 1865
	private static readonly IntPtr NativeMethodInfoPtr_SetInstruments_Private_Void_0;

	// Token: 0x0400074A RID: 1866
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x0400074B RID: 1867
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_IEnumerator_0;

	// Token: 0x0400074C RID: 1868
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x0200006A RID: 106
	[ObfuscatedName("MidiInstruments/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06000A99 RID: 2713 RVA: 0x00030CB8 File Offset: 0x0002EEB8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00030D04 File Offset: 0x0002EF04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949309, XrefRangeEnd = 949313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _Start_b__4_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__4_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00030D54 File Offset: 0x0002EF54
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique()
		{
			Il2CppClassPointerStore<MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr);
			MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9");
			MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, "<>9__4_0");
			MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664420);
			MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeMethodInfoPtr__Start_b__4_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>.NativeClassPtr, 100664421);
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x000024BB File Offset: 0x000006BB
		public ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x00030DD0 File Offset: 0x0002EFD0
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x00030DFB File Offset: 0x0002EFFB
		public unsafe static MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00030E10 File Offset: 0x0002F010
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x00030E3B File Offset: 0x0002F03B
		public unsafe static Func<bool> __9__4_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiInstruments.ObjectCompilerGeneratedNPrivateSealedObFu1BoUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400074D RID: 1869
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x0400074E RID: 1870
		private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

		// Token: 0x0400074F RID: 1871
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000750 RID: 1872
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__4_0_Internal_Boolean_0;
	}

	// Token: 0x0200006B RID: 107
	[ObfuscatedName("MidiInstruments/<Start>d__4")]
	public sealed class _Start_d__4 : global::Il2CppSystem.Object
	{
		// Token: 0x06000AA1 RID: 2721 RVA: 0x00030E50 File Offset: 0x0002F050
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe _Start_d__4(int param_1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments._Start_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00030EB0 File Offset: 0x0002F0B0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_IDisposable_Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments._Start_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00030EF4 File Offset: 0x0002F0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949313, XrefRangeEnd = 949334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments._Start_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00030F44 File Offset: 0x0002F144
		public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments._Start_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00030F9C File Offset: 0x0002F19C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949334, XrefRangeEnd = 949340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Collections_IEnumerator_Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments._Start_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00030FE0 File Offset: 0x0002F1E0
		public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiInstruments._Start_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00031038 File Offset: 0x0002F238
		// Note: this type is marked as 'beforefieldinit'.
		static _Start_d__4()
		{
			Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiInstruments>.NativeClassPtr, "<Start>d__4");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr);
			MidiInstruments._Start_d__4.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr, "<>1__state");
			MidiInstruments._Start_d__4.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr, "<>2__current");
			MidiInstruments._Start_d__4.NativeFieldInfoPtr_field_Public_MidiInstruments_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr, "<>4__this");
			MidiInstruments._Start_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr, 100664422);
			MidiInstruments._Start_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr, 100664423);
			MidiInstruments._Start_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr, 100664424);
			MidiInstruments._Start_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr, 100664425);
			MidiInstruments._Start_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr, 100664426);
			MidiInstruments._Start_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiInstruments._Start_d__4>.NativeClassPtr, 100664427);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x000024BB File Offset: 0x000006BB
		public _Start_d__4(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00031118 File Offset: 0x0002F318
		// (set) Token: 0x06000AAA RID: 2730 RVA: 0x00031140 File Offset: 0x0002F340
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments._Start_d__4.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments._Start_d__4.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00031164 File Offset: 0x0002F364
		// (set) Token: 0x06000AAC RID: 2732 RVA: 0x00031198 File Offset: 0x0002F398
		public unsafe global::Il2CppSystem.Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments._Start_d__4.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments._Start_d__4.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x000311C0 File Offset: 0x0002F3C0
		// (set) Token: 0x06000AAE RID: 2734 RVA: 0x000311F4 File Offset: 0x0002F3F4
		public unsafe MidiInstruments field_Public_MidiInstruments_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments._Start_d__4.NativeFieldInfoPtr_field_Public_MidiInstruments_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiInstruments>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiInstruments._Start_d__4.NativeFieldInfoPtr_field_Public_MidiInstruments_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000751 RID: 1873
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000752 RID: 1874
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000753 RID: 1875
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiInstruments_0;

		// Token: 0x04000754 RID: 1876
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000755 RID: 1877
		private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000756 RID: 1878
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04000757 RID: 1879
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

		// Token: 0x04000758 RID: 1880
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000759 RID: 1881
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
	}
}
