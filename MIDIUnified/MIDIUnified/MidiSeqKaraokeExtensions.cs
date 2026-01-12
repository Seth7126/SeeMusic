using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

// Token: 0x0200002D RID: 45
public static class MidiSeqKaraokeExtensions : Object
{
	// Token: 0x060004C9 RID: 1225 RVA: 0x000184C0 File Offset: 0x000166C0
	[CallerCount(0)]
	public unsafe static double ToTicks(this double time, int ppqn, int tempo)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref time;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ppqn;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tempo;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTicks_Public_Static_Double_Double_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x0001853C File Offset: 0x0001673C
	[CallerCount(0)]
	public unsafe static double ToTime(this double ticks, int ppqn, int tempo)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref ticks;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ppqn;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tempo;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTime_Public_Static_Double_Double_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x000185B8 File Offset: 0x000167B8
	[CallerCount(0)]
	public unsafe static double ToTicks(this float time, int ppqn, int tempo)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref time;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ppqn;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tempo;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTicks_Public_Static_Double_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x00018634 File Offset: 0x00016834
	[CallerCount(0)]
	public unsafe static double ToTime(this float ticks, int ppqn, int tempo)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref ticks;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ppqn;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tempo;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTime_Public_Static_Double_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x000186B0 File Offset: 0x000168B0
	[CallerCount(0)]
	public unsafe static double ToTime(this long ticks, int ppqn, int tempo)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref ticks;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ppqn;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tempo;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTime_Public_Static_Double_Int64_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x0001872C File Offset: 0x0001692C
	[CallerCount(0)]
	public unsafe static double ToTime(this int ticks, int ppqn, int tempo)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref ticks;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ppqn;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tempo;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTime_Public_Static_Double_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x000187A8 File Offset: 0x000169A8
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSeqKaraokeExtensions()
	{
		Il2CppClassPointerStore<MidiSeqKaraokeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiSeqKaraokeExtensions");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraokeExtensions>.NativeClassPtr);
		MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTicks_Public_Static_Double_Double_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeExtensions>.NativeClassPtr, 100663861);
		MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTime_Public_Static_Double_Double_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeExtensions>.NativeClassPtr, 100663862);
		MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTicks_Public_Static_Double_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeExtensions>.NativeClassPtr, 100663863);
		MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTime_Public_Static_Double_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeExtensions>.NativeClassPtr, 100663864);
		MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTime_Public_Static_Double_Int64_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeExtensions>.NativeClassPtr, 100663865);
		MidiSeqKaraokeExtensions.NativeMethodInfoPtr_ToTime_Public_Static_Double_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraokeExtensions>.NativeClassPtr, 100663866);
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x000024BB File Offset: 0x000006BB
	public MidiSeqKaraokeExtensions(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000363 RID: 867
	private static readonly IntPtr NativeMethodInfoPtr_ToTicks_Public_Static_Double_Double_Int32_Int32_0;

	// Token: 0x04000364 RID: 868
	private static readonly IntPtr NativeMethodInfoPtr_ToTime_Public_Static_Double_Double_Int32_Int32_0;

	// Token: 0x04000365 RID: 869
	private static readonly IntPtr NativeMethodInfoPtr_ToTicks_Public_Static_Double_Single_Int32_Int32_0;

	// Token: 0x04000366 RID: 870
	private static readonly IntPtr NativeMethodInfoPtr_ToTime_Public_Static_Double_Single_Int32_Int32_0;

	// Token: 0x04000367 RID: 871
	private static readonly IntPtr NativeMethodInfoPtr_ToTime_Public_Static_Double_Int64_Int32_Int32_0;

	// Token: 0x04000368 RID: 872
	private static readonly IntPtr NativeMethodInfoPtr_ToTime_Public_Static_Double_Int32_Int32_Int32_0;
}
