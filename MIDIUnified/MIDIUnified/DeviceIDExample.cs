using System;
using ForieroEngine.MIDIUnified.Plugins;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class DeviceIDExample : MonoBehaviour
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941615, XrefRangeEnd = 941736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceIDExample.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00002094 File Offset: 0x00000294
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941736, XrefRangeEnd = 941745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DeviceIDExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeviceIDExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceIDExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000020E0 File Offset: 0x000002E0
	// Note: this type is marked as 'beforefieldinit'.
	static DeviceIDExample()
	{
		Il2CppClassPointerStore<DeviceIDExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "DeviceIDExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeviceIDExample>.NativeClassPtr);
		DeviceIDExample.NativeFieldInfoPtr_MCU1Port = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceIDExample>.NativeClassPtr, "MCU1Port");
		DeviceIDExample.NativeFieldInfoPtr_MCU2Port = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceIDExample>.NativeClassPtr, "MCU2Port");
		DeviceIDExample.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceIDExample>.NativeClassPtr, 100663297);
		DeviceIDExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceIDExample>.NativeClassPtr, 100663298);
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002160 File Offset: 0x00000360
	public DeviceIDExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000005 RID: 5 RVA: 0x0000216C File Offset: 0x0000036C
	// (set) Token: 0x06000006 RID: 6 RVA: 0x00002195 File Offset: 0x00000395
	public unsafe string MCU1Port
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceIDExample.NativeFieldInfoPtr_MCU1Port);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceIDExample.NativeFieldInfoPtr_MCU1Port), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000007 RID: 7 RVA: 0x000021BC File Offset: 0x000003BC
	// (set) Token: 0x06000008 RID: 8 RVA: 0x000021E5 File Offset: 0x000003E5
	public unsafe string MCU2Port
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceIDExample.NativeFieldInfoPtr_MCU2Port);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeviceIDExample.NativeFieldInfoPtr_MCU2Port), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeFieldInfoPtr_MCU1Port;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeFieldInfoPtr_MCU2Port;

	// Token: 0x04000003 RID: 3
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04000004 RID: 4
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000003 RID: 3
	[ObfuscatedName("DeviceIDExample/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06000009 RID: 9 RVA: 0x0000220C File Offset: 0x0000040C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002258 File Offset: 0x00000458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941552, XrefRangeEnd = 941563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Start_b__2_0(MidiDevice m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__Start_b__2_0_Internal_Void_MidiDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022B4 File Offset: 0x000004B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941563, XrefRangeEnd = 941574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Start_b__2_1(MidiDevice m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__Start_b__2_1_Internal_Void_MidiDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002310 File Offset: 0x00000510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941574, XrefRangeEnd = 941588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Start_b__2_2(MidiDevice m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__Start_b__2_2_Internal_Void_MidiDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000236C File Offset: 0x0000056C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941588, XrefRangeEnd = 941615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Start_b__2_3(MidiDevice m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__Start_b__2_3_Internal_Void_MidiDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023C8 File Offset: 0x000005C8
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique()
		{
			Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DeviceIDExample>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr);
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, "<>9");
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, "<>9__2_0");
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, "<>9__2_1");
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, "<>9__2_2");
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, "<>9__2_3");
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, 100663300);
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__Start_b__2_0_Internal_Void_MidiDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, 100663301);
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__Start_b__2_1_Internal_Void_MidiDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, 100663302);
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__Start_b__2_2_Internal_Void_MidiDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, 100663303);
			DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeMethodInfoPtr__Start_b__2_3_Internal_Void_MidiDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>.NativeClassPtr, 100663304);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000024BB File Offset: 0x000006BB
		public ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000024C4 File Offset: 0x000006C4
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000024EF File Offset: 0x000006EF
		public unsafe static DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002504 File Offset: 0x00000704
		// (set) Token: 0x06000013 RID: 19 RVA: 0x0000252F File Offset: 0x0000072F
		public unsafe static Action<MidiDevice> __9__2_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002544 File Offset: 0x00000744
		// (set) Token: 0x06000015 RID: 21 RVA: 0x0000256F File Offset: 0x0000076F
		public unsafe static Action<MidiDevice> __9__2_1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002584 File Offset: 0x00000784
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000025AF File Offset: 0x000007AF
		public unsafe static Action<MidiDevice> __9__2_2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000025C4 File Offset: 0x000007C4
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000025EF File Offset: 0x000007EF
		public unsafe static Action<MidiDevice> __9__2_3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiDevice>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DeviceIDExample.ObjectCompilerGeneratedNPrivateSealedObAc1MiAc1MiAc1MiUnique.NativeFieldInfoPtr___9__2_3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr___9__2_1;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr___9__2_2;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr___9__2_3;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__2_0_Internal_Void_MidiDevice_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__2_1_Internal_Void_MidiDevice_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__2_2_Internal_Void_MidiDevice_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr__Start_b__2_3_Internal_Void_MidiDevice_0;
	}
}
