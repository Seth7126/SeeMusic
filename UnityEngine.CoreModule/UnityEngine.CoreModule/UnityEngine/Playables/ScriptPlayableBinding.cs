using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Playables
{
	// Token: 0x0200098A RID: 2442
	public static class ScriptPlayableBinding : Object
	{
		// Token: 0x060033ED RID: 13293 RVA: 0x000A8F5C File Offset: 0x000A715C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 846385, RefRangeEnd = 846387, XrefRangeStart = 846368, XrefRangeEnd = 846385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableBinding Create(string name, Object key, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayableBinding.NativeMethodInfoPtr_Create_Public_Static_PlayableBinding_String_Object_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new PlayableBinding(intPtr);
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x000A8FE0 File Offset: 0x000A71E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 846387, XrefRangeEnd = 846398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlayableOutput CreateScriptOutput(PlayableGraph graph, string name)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref graph;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptPlayableBinding.NativeMethodInfoPtr_CreateScriptOutput_Private_Static_PlayableOutput_PlayableGraph_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000A904C File Offset: 0x000A724C
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptPlayableBinding()
		{
			Il2CppClassPointerStore<ScriptPlayableBinding>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "ScriptPlayableBinding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptPlayableBinding>.NativeClassPtr);
			ScriptPlayableBinding.NativeMethodInfoPtr_Create_Public_Static_PlayableBinding_String_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayableBinding>.NativeClassPtr, 100667175);
			ScriptPlayableBinding.NativeMethodInfoPtr_CreateScriptOutput_Private_Static_PlayableOutput_PlayableGraph_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptPlayableBinding>.NativeClassPtr, 100667176);
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000039F2 File Offset: 0x00001BF2
		public ScriptPlayableBinding(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040020FA RID: 8442
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_PlayableBinding_String_Object_Type_0;

		// Token: 0x040020FB RID: 8443
		private static readonly IntPtr NativeMethodInfoPtr_CreateScriptOutput_Private_Static_PlayableOutput_PlayableGraph_String_0;
	}
}
