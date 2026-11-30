using UnityEngine;

public class Player
{
    private Transform _transform;
    private float _speed = 5f;

    // すでにTransformがある場合用
    public Player(Transform playerTransform)
    {
        _transform = playerTransform;
    }

    // 自分でCubeを生成する場合用のコンストラクタ（引数なし）
    public Player()
    {
        CreateShape(Vector3.zero, Vector3.zero, Vector3.one);
    }

    public void ManualUpdate(float deltaTime)
    {
        // _transformがnull（未生成）なら何もしない安全対策
        if (_transform == null) return;

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, 0, moveZ) * _speed * deltaTime;
        _transform.position += movement;
    }

    // 位置・角度・大きさを引数で受け取ってCubeを生成する
    public void CreateShape(Vector3 position, Vector3 angles, Vector3 scale)
    {
        // ダブルクォーテーションを外し、GameObject型で受け取る
        GameObject shape = GameObject.CreatePrimitive(PrimitiveType.Cube);

        shape.transform.position = position;
        shape.transform.eulerAngles = angles; // transformのスペル修正
        shape.transform.localScale = scale;

        // 生成したCubeを移動対象として保持する
        _transform = shape.transform;
    }
}
