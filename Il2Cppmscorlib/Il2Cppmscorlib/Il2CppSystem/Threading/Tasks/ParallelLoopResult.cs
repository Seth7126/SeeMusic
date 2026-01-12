using System;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002D7 RID: 727
	public sealed class ParallelLoopResult : ValueType
	{
		// Token: 0x06002362 RID: 9058 RVA: 0x000CB838 File Offset: 0x000C9A38
		// Note: this type is marked as 'beforefieldinit'.
		static ParallelLoopResult()
		{
			Il2CppClassPointerStore<ParallelLoopResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ParallelLoopResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParallelLoopResult>.NativeClassPtr);
			ParallelLoopResult.NativeFieldInfoPtr__completed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelLoopResult>.NativeClassPtr, "_completed");
			ParallelLoopResult.NativeFieldInfoPtr__lowestBreakIteration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParallelLoopResult>.NativeClassPtr, "_lowestBreakIteration");
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ParallelLoopResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x000CB890 File Offset: 0x000C9A90
		public ParallelLoopResult()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParallelLoopResult>.NativeClassPtr))
		{
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06002365 RID: 9061 RVA: 0x000CB8A4 File Offset: 0x000C9AA4
		// (set) Token: 0x06002366 RID: 9062 RVA: 0x000CB8CC File Offset: 0x000C9ACC
		public unsafe bool _completed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopResult.NativeFieldInfoPtr__completed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopResult.NativeFieldInfoPtr__completed)) = value;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x000CB8F0 File Offset: 0x000C9AF0
		// (set) Token: 0x06002368 RID: 9064 RVA: 0x000CB922 File Offset: 0x000C9B22
		public Nullable<long> _lowestBreakIteration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopResult.NativeFieldInfoPtr__lowestBreakIteration);
				return new Nullable<long>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<long>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParallelLoopResult.NativeFieldInfoPtr__lowestBreakIteration), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<long>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040020C5 RID: 8389
		private static readonly IntPtr NativeFieldInfoPtr__completed;

		// Token: 0x040020C6 RID: 8390
		private static readonly IntPtr NativeFieldInfoPtr__lowestBreakIteration;
	}
}
