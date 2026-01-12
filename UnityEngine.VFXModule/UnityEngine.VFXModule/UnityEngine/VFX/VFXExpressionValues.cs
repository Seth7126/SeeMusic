using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.VFX
{
	// Token: 0x02000018 RID: 24
	public class VFXExpressionValues : Object
	{
		// Token: 0x0600007B RID: 123 RVA: 0x000032B0 File Offset: 0x000014B0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXExpressionValues()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXExpressionValues.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000032FC File Offset: 0x000014FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174370, XrefRangeEnd = 1174374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VFXExpressionValues CreateExpressionValuesWrapper(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXExpressionValues.NativeMethodInfoPtr_CreateExpressionValuesWrapper_Internal_Static_VFXExpressionValues_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VFXExpressionValues>(intPtr3) : null;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003358 File Offset: 0x00001558
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174376, RefRangeEnd = 1174377, XrefRangeStart = 1174374, XrefRangeEnd = 1174376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetBool(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXExpressionValues.NativeMethodInfoPtr_GetBool_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000033BC File Offset: 0x000015BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174379, RefRangeEnd = 1174380, XrefRangeStart = 1174377, XrefRangeEnd = 1174379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetInt(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXExpressionValues.NativeMethodInfoPtr_GetInt_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003420 File Offset: 0x00001620
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1174382, RefRangeEnd = 1174383, XrefRangeStart = 1174380, XrefRangeEnd = 1174382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint GetUInt(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXExpressionValues.NativeMethodInfoPtr_GetUInt_Public_UInt32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003484 File Offset: 0x00001684
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1174385, RefRangeEnd = 1174389, XrefRangeStart = 1174383, XrefRangeEnd = 1174385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetFloat(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXExpressionValues.NativeMethodInfoPtr_GetFloat_Public_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000034E8 File Offset: 0x000016E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1174391, RefRangeEnd = 1174393, XrefRangeStart = 1174389, XrefRangeEnd = 1174391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 GetVector3(int nameID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXExpressionValues.NativeMethodInfoPtr_GetVector3_Public_Vector3_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000354C File Offset: 0x0000174C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174393, XrefRangeEnd = 1174395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetVector3_Injected(int nameID, out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nameID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXExpressionValues.NativeMethodInfoPtr_GetVector3_Injected_Private_Void_Int32_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000035B4 File Offset: 0x000017B4
		// Note: this type is marked as 'beforefieldinit'.
		static VFXExpressionValues()
		{
			Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VFXModule.dll", "UnityEngine.VFX", "VFXExpressionValues");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr);
			VFXExpressionValues.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr, "m_Ptr");
			VFXExpressionValues.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr, 100663322);
			VFXExpressionValues.NativeMethodInfoPtr_CreateExpressionValuesWrapper_Internal_Static_VFXExpressionValues_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr, 100663323);
			VFXExpressionValues.NativeMethodInfoPtr_GetBool_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr, 100663324);
			VFXExpressionValues.NativeMethodInfoPtr_GetInt_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr, 100663325);
			VFXExpressionValues.NativeMethodInfoPtr_GetUInt_Public_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr, 100663326);
			VFXExpressionValues.NativeMethodInfoPtr_GetFloat_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr, 100663327);
			VFXExpressionValues.NativeMethodInfoPtr_GetVector3_Public_Vector3_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr, 100663328);
			VFXExpressionValues.NativeMethodInfoPtr_GetVector3_Injected_Private_Void_Int32_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXExpressionValues>.NativeClassPtr, 100663329);
			VFXExpressionValues.GetTextureDelegateField = IL2CPP.ResolveICall<VFXExpressionValues.GetTextureDelegate>("UnityEngine.VFX.VFXExpressionValues::GetTexture");
			VFXExpressionValues.GetMeshDelegateField = IL2CPP.ResolveICall<VFXExpressionValues.GetMeshDelegate>("UnityEngine.VFX.VFXExpressionValues::GetMesh");
			VFXExpressionValues.Internal_GetAnimationCurveFromScriptDelegateField = IL2CPP.ResolveICall<VFXExpressionValues.Internal_GetAnimationCurveFromScriptDelegate>("UnityEngine.VFX.VFXExpressionValues::Internal_GetAnimationCurveFromScript");
			VFXExpressionValues.Internal_GetGradientFromScriptDelegateField = IL2CPP.ResolveICall<VFXExpressionValues.Internal_GetGradientFromScriptDelegate>("UnityEngine.VFX.VFXExpressionValues::Internal_GetGradientFromScript");
			VFXExpressionValues.GetVector2_InjectedDelegateField = IL2CPP.ResolveICall<VFXExpressionValues.GetVector2_InjectedDelegate>("UnityEngine.VFX.VFXExpressionValues::GetVector2_Injected");
			VFXExpressionValues.GetVector4_InjectedDelegateField = IL2CPP.ResolveICall<VFXExpressionValues.GetVector4_InjectedDelegate>("UnityEngine.VFX.VFXExpressionValues::GetVector4_Injected");
			VFXExpressionValues.GetMatrix4x4_InjectedDelegateField = IL2CPP.ResolveICall<VFXExpressionValues.GetMatrix4x4_InjectedDelegate>("UnityEngine.VFX.VFXExpressionValues::GetMatrix4x4_Injected");
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002D11 File Offset: 0x00000F11
		public VFXExpressionValues(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003704 File Offset: 0x00001904
		// (set) Token: 0x06000086 RID: 134 RVA: 0x0000372C File Offset: 0x0000192C
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXExpressionValues.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXExpressionValues.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003750 File Offset: 0x00001950
		public Vector2 GetVector2(int nameID)
		{
			Vector2 vector;
			this.GetVector2_Injected(nameID, out vector);
			return vector;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003768 File Offset: 0x00001968
		public Vector4 GetVector4(int nameID)
		{
			Vector4 vector;
			this.GetVector4_Injected(nameID, out vector);
			return vector;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003780 File Offset: 0x00001980
		public Matrix4x4 GetMatrix4x4(int nameID)
		{
			Matrix4x4 matrix4x;
			this.GetMatrix4x4_Injected(nameID, out matrix4x);
			return matrix4x;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003798 File Offset: 0x00001998
		public Texture GetTexture(int nameID)
		{
			IntPtr intPtr = VFXExpressionValues.GetTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000037D4 File Offset: 0x000019D4
		public Mesh GetMesh(int nameID)
		{
			IntPtr intPtr = VFXExpressionValues.GetMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003810 File Offset: 0x00001A10
		public AnimationCurve GetAnimationCurve(int nameID)
		{
			AnimationCurve animationCurve = new AnimationCurve();
			this.Internal_GetAnimationCurveFromScript(nameID, animationCurve);
			return animationCurve;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003832 File Offset: 0x00001A32
		public void Internal_GetAnimationCurveFromScript(int nameID, AnimationCurve curve)
		{
			VFXExpressionValues.Internal_GetAnimationCurveFromScriptDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(curve));
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003854 File Offset: 0x00001A54
		public Gradient GetGradient(int nameID)
		{
			Gradient gradient = new Gradient();
			this.Internal_GetGradientFromScript(nameID, gradient);
			return gradient;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003876 File Offset: 0x00001A76
		public void Internal_GetGradientFromScript(int nameID, Gradient gradient)
		{
			VFXExpressionValues.Internal_GetGradientFromScriptDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, IL2CPP.Il2CppObjectBaseToPtr(gradient));
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003898 File Offset: 0x00001A98
		public bool GetBool(string name)
		{
			return this.GetBool(Shader.PropertyToID(name));
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000038B8 File Offset: 0x00001AB8
		public int GetInt(string name)
		{
			return this.GetInt(Shader.PropertyToID(name));
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000038D8 File Offset: 0x00001AD8
		public uint GetUInt(string name)
		{
			return this.GetUInt(Shader.PropertyToID(name));
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000038F8 File Offset: 0x00001AF8
		public float GetFloat(string name)
		{
			return this.GetFloat(Shader.PropertyToID(name));
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00003918 File Offset: 0x00001B18
		public Vector2 GetVector2(string name)
		{
			return this.GetVector2(Shader.PropertyToID(name));
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003938 File Offset: 0x00001B38
		public Vector3 GetVector3(string name)
		{
			return this.GetVector3(Shader.PropertyToID(name));
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00003958 File Offset: 0x00001B58
		public Vector4 GetVector4(string name)
		{
			return this.GetVector4(Shader.PropertyToID(name));
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00003978 File Offset: 0x00001B78
		public Matrix4x4 GetMatrix4x4(string name)
		{
			return this.GetMatrix4x4(Shader.PropertyToID(name));
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003998 File Offset: 0x00001B98
		public Texture GetTexture(string name)
		{
			return this.GetTexture(Shader.PropertyToID(name));
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000039B8 File Offset: 0x00001BB8
		public AnimationCurve GetAnimationCurve(string name)
		{
			return this.GetAnimationCurve(Shader.PropertyToID(name));
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000039D8 File Offset: 0x00001BD8
		public Gradient GetGradient(string name)
		{
			return this.GetGradient(Shader.PropertyToID(name));
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000039F8 File Offset: 0x00001BF8
		public Mesh GetMesh(string name)
		{
			return this.GetMesh(Shader.PropertyToID(name));
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003A16 File Offset: 0x00001C16
		public void GetVector2_Injected(int nameID, out Vector2 ret)
		{
			VFXExpressionValues.GetVector2_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003A30 File Offset: 0x00001C30
		public void GetVector4_Injected(int nameID, out Vector4 ret)
		{
			VFXExpressionValues.GetVector4_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003A4A File Offset: 0x00001C4A
		public void GetMatrix4x4_Injected(int nameID, out Matrix4x4 ret)
		{
			VFXExpressionValues.GetMatrix4x4_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), nameID, out ret);
		}

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_CreateExpressionValuesWrapper_Internal_Static_VFXExpressionValues_IntPtr_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_GetBool_Public_Boolean_Int32_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_GetInt_Public_Int32_Int32_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_GetUInt_Public_UInt32_Int32_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_GetFloat_Public_Single_Int32_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_GetVector3_Public_Vector3_Int32_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_GetVector3_Injected_Private_Void_Int32_byref_Vector3_0;

		// Token: 0x04000039 RID: 57
		private static readonly VFXExpressionValues.GetTextureDelegate GetTextureDelegateField;

		// Token: 0x0400003A RID: 58
		private static readonly VFXExpressionValues.GetMeshDelegate GetMeshDelegateField;

		// Token: 0x0400003B RID: 59
		private static readonly VFXExpressionValues.Internal_GetAnimationCurveFromScriptDelegate Internal_GetAnimationCurveFromScriptDelegateField;

		// Token: 0x0400003C RID: 60
		private static readonly VFXExpressionValues.Internal_GetGradientFromScriptDelegate Internal_GetGradientFromScriptDelegateField;

		// Token: 0x0400003D RID: 61
		private static readonly VFXExpressionValues.GetVector2_InjectedDelegate GetVector2_InjectedDelegateField;

		// Token: 0x0400003E RID: 62
		private static readonly VFXExpressionValues.GetVector4_InjectedDelegate GetVector4_InjectedDelegateField;

		// Token: 0x0400003F RID: 63
		private static readonly VFXExpressionValues.GetMatrix4x4_InjectedDelegate GetMatrix4x4_InjectedDelegateField;

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x060000A0 RID: 160
		private delegate IntPtr GetTextureDelegate(IntPtr @this, int nameID);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x060000A2 RID: 162
		private delegate IntPtr GetMeshDelegate(IntPtr @this, int nameID);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x060000A4 RID: 164
		private delegate void Internal_GetAnimationCurveFromScriptDelegate(IntPtr @this, int nameID, IntPtr curve);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x060000A6 RID: 166
		private delegate void Internal_GetGradientFromScriptDelegate(IntPtr @this, int nameID, IntPtr gradient);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x060000A8 RID: 168
		private delegate void GetVector2_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x060000AA RID: 170
		private delegate void GetVector4_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000AC RID: 172
		private delegate void GetMatrix4x4_InjectedDelegate(IntPtr @this, int nameID, [Out] IntPtr ret);
	}
}
