using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Playables
{
	// Token: 0x0200098B RID: 2443
	[StructLayout(2)]
	public struct ScriptPlayableOutput
	{
		// Token: 0x060033F1 RID: 13297 RVA: 0x000A90A4 File Offset: 0x000A72A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846398, XrefRangeEnd = 846409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ScriptPlayableOutput Create(PlayableGraph graph, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayableOutput.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayableOutput_PlayableGraph_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x000A9110 File Offset: 0x000A7310
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 846422, RefRangeEnd = 846425, XrefRangeStart = 846409, XrefRangeEnd = 846422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptPlayableOutput(PlayableOutputHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayableOutput.NativeMethodInfoPtr__ctor_Internal_Void_PlayableOutputHandle_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060033F3 RID: 13299 RVA: 0x000A9158 File Offset: 0x000A7358
		public unsafe static ScriptPlayableOutput Null
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846425, XrefRangeEnd = 846433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayableOutput.NativeMethodInfoPtr_get_Null_Public_Static_get_ScriptPlayableOutput_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033F4 RID: 13300 RVA: 0x000A919C File Offset: 0x000A739C
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableOutputHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033F5 RID: 13301 RVA: 0x000A91E0 File Offset: 0x000A73E0
		[CallerCount(0)]
		public unsafe static implicit operator PlayableOutput(ScriptPlayableOutput output)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref output;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayableOutput.NativeMethodInfoPtr_op_Implicit_Public_Static_PlayableOutput_ScriptPlayableOutput_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033F6 RID: 13302 RVA: 0x000A9234 File Offset: 0x000A7434
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptPlayableOutput()
		{
			Il2CppClassPointerStore<ScriptPlayableOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "ScriptPlayableOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptPlayableOutput>.NativeClassPtr);
			ScriptPlayableOutput.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptPlayableOutput>.NativeClassPtr, "m_Handle");
			ScriptPlayableOutput.NativeMethodInfoPtr_Create_Public_Static_ScriptPlayableOutput_PlayableGraph_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayableOutput>.NativeClassPtr, 100667177);
			ScriptPlayableOutput.NativeMethodInfoPtr__ctor_Internal_Void_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayableOutput>.NativeClassPtr, 100667178);
			ScriptPlayableOutput.NativeMethodInfoPtr_get_Null_Public_Static_get_ScriptPlayableOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayableOutput>.NativeClassPtr, 100667179);
			ScriptPlayableOutput.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayableOutput>.NativeClassPtr, 100667180);
			ScriptPlayableOutput.NativeMethodInfoPtr_op_Implicit_Public_Static_PlayableOutput_ScriptPlayableOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayableOutput>.NativeClassPtr, 100667181);
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x000A92DC File Offset: 0x000A74DC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ScriptPlayableOutput>.NativeClassPtr, ref this));
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x000A92F0 File Offset: 0x000A74F0
		public static explicit operator ScriptPlayableOutput(PlayableOutput output)
		{
			return new ScriptPlayableOutput(output.GetHandle());
		}

		// Token: 0x040020FC RID: 8444
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x040020FD RID: 8445
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ScriptPlayableOutput_PlayableGraph_String_0;

		// Token: 0x040020FE RID: 8446
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableOutputHandle_0;

		// Token: 0x040020FF RID: 8447
		private static readonly IntPtr NativeMethodInfoPtr_get_Null_Public_Static_get_ScriptPlayableOutput_0;

		// Token: 0x04002100 RID: 8448
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableOutputHandle_0;

		// Token: 0x04002101 RID: 8449
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_PlayableOutput_ScriptPlayableOutput_0;

		// Token: 0x04002102 RID: 8450
		[FieldOffset(0)]
		public PlayableOutputHandle m_Handle;
	}
}
